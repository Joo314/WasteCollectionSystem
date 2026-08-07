using Moq;
using FluentAssertions;
using MockQueryable.Moq;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class AdminServiceTests
    {
        private readonly Mock<IGenericRepository<Transaction>> _mockTransactionRepository;
        private readonly AdminService _sut;

        public AdminServiceTests()
        {
            _mockTransactionRepository = new Mock<IGenericRepository<Transaction>>();
            _sut = new AdminService(_mockTransactionRepository.Object);
        }

        #region GetTransactionsAsync

        [Fact]
        public async Task GetTransactionsAsync_ReturnsAllTransactionsUnfiltered()
        {
            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = Guid.NewGuid(), TotalAmount = 100 },
                new Transaction { Id = Guid.NewGuid(), VendorId = Guid.NewGuid(), TotalAmount = 200 },
                new Transaction { Id = Guid.NewGuid(), VendorId = Guid.NewGuid(), TotalAmount = 300 },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var result = await _sut.GetTransactionsAsync();

            result.Should().HaveCount(3);
        }

        #endregion
    }
}
