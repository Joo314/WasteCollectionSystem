using Moq;
using FluentAssertions;
using MockQueryable.Moq;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class PayoutServiceTests
    {
        private readonly Mock<IGenericRepository<Transaction>> _mockTransactionRepository;
        private readonly Mock<IGenericRepository<Payout>> _mockPayoutRepository;
        private readonly PayoutService _sut;

        public PayoutServiceTests()
        {
            _mockTransactionRepository = new Mock<IGenericRepository<Transaction>>();
            _mockPayoutRepository = new Mock<IGenericRepository<Payout>>();

            _sut = new PayoutService(_mockTransactionRepository.Object, _mockPayoutRepository.Object);
        }

        #region GetPayoutSummaryDTOAsync (all vendors)

        [Fact]
        public async Task GetPayoutSummaryDTOAsync_TwoVendorsSameMonth_ReturnsTwoSeparateGroups()
        {
            var vendorAId = Guid.NewGuid();
            var vendorBId = Guid.NewGuid();
            var sameDate = new DateTime(2026, 6, 15);

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorAId, VendorAmount = 100, CreatedAt = sameDate },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorAId, VendorAmount = 50, CreatedAt = sameDate },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorBId, VendorAmount = 200, CreatedAt = sameDate },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var result = await _sut.GetPayoutSummaryDTOAsync();

            result.Should().HaveCount(2);
            result.First(g => g.VendorId == vendorAId).TotalPayout.Should().Be(150);
            result.First(g => g.VendorId == vendorBId).TotalPayout.Should().Be(200);
        }

        [Fact]
        public async Task GetPayoutSummaryDTOAsync_SameVendorDifferentMonths_ReturnsTwoSeparateGroups()
        {
            var vendorId = Guid.NewGuid();

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 100, CreatedAt = new DateTime(2026, 5, 10) },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 300, CreatedAt = new DateTime(2026, 6, 10) },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var result = await _sut.GetPayoutSummaryDTOAsync();

            result.Should().HaveCount(2);
            result.First(g => g.Month == 5).TotalPayout.Should().Be(100);
            result.First(g => g.Month == 6).TotalPayout.Should().Be(300);
        }

        #endregion

        #region GetPayoutSummaryDTOAsync (single vendor)

        [Fact]
        public async Task GetPayoutSummaryDTOAsync_WithVendorId_ReturnsOnlyThatVendorsSummary()
        {
            var vendorAId = Guid.NewGuid();
            var vendorBId = Guid.NewGuid();
            var sameDate = new DateTime(2026, 6, 15);

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorAId, VendorAmount = 100, CreatedAt = sameDate },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorBId, VendorAmount = 200, CreatedAt = sameDate },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var result = await _sut.GetPayoutSummaryDTOAsync(vendorAId);

            result.Should().HaveCount(1);
            result.First().VendorId.Should().Be(vendorAId);
            result.First().TotalPayout.Should().Be(100);
        }

        #endregion

        #region GenerateMonthlyPayoutsAsync

        [Fact]
        public async Task GenerateMonthlyPayoutsAsync_NewMonthWithNoExistingPayout_CreatesPayout()
        {
            var vendorId = Guid.NewGuid();
            var date = new DateTime(2026, 6, 15);

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 100, CreatedAt = date },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 50, CreatedAt = date },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var emptyPayouts = new List<Payout>().BuildMock();
            _mockPayoutRepository.Setup(r => r.Query()).Returns(emptyPayouts);

            Payout? capturedPayout = null;
            _mockPayoutRepository.Setup(r => r.AddAsync(It.IsAny<Payout>()))
                .Callback<Payout>(p => capturedPayout = p)
                .Returns(Task.CompletedTask);

            await _sut.GenerateMonthlyPayoutsAsync();

            capturedPayout.Should().NotBeNull();
            capturedPayout!.VendorId.Should().Be(vendorId);
            capturedPayout.TotalAmount.Should().Be(150);
            _mockPayoutRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GenerateMonthlyPayoutsAsync_PayoutAlreadyExistsForMonth_DoesNotCreateDuplicate()
        {
            var vendorId = Guid.NewGuid();
            var date = new DateTime(2026, 6, 15);

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 100, CreatedAt = date },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var existingPayouts = new List<Payout>
            {
                new Payout { Id = Guid.NewGuid(), VendorId = vendorId, Month = 6, Year = 2026, TotalAmount = 100 }
            }.BuildMock();
            _mockPayoutRepository.Setup(r => r.Query()).Returns(existingPayouts);

            await _sut.GenerateMonthlyPayoutsAsync();

            _mockPayoutRepository.Verify(r => r.AddAsync(It.IsAny<Payout>()), Times.Never);
        }

        [Fact]
        public async Task GenerateMonthlyPayoutsAsync_TotalAmount_EqualsSumOfVendorAmounts()
        {
            var vendorId = Guid.NewGuid();
            var date = new DateTime(2026, 6, 15);

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 85, CreatedAt = date },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 42.5m, CreatedAt = date },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorId, VendorAmount = 17.5m, CreatedAt = date },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var emptyPayouts = new List<Payout>().BuildMock();
            _mockPayoutRepository.Setup(r => r.Query()).Returns(emptyPayouts);

            Payout? capturedPayout = null;
            _mockPayoutRepository.Setup(r => r.AddAsync(It.IsAny<Payout>()))
                .Callback<Payout>(p => capturedPayout = p)
                .Returns(Task.CompletedTask);

            await _sut.GenerateMonthlyPayoutsAsync();

            capturedPayout!.TotalAmount.Should().Be(145);
        }

        #endregion
    }
}
