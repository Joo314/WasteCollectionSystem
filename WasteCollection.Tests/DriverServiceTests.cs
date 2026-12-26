using Moq;
using FluentAssertions;
using MockQueryable;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class DriverServiceTests
    {
        private readonly Mock<IGenericRepository<WastePickupRequest>> _mockRequestRepository;
        private readonly Mock<IGenericRepository<Transaction>> _mockTransactionRepository;
        private readonly Mock<IGenericRepository<DriverSchedule>> _mockScheduleRepository;
        private readonly DriverService _sut;

        public DriverServiceTests()
        {
            _mockRequestRepository = new Mock<IGenericRepository<WastePickupRequest>>();
            _mockTransactionRepository = new Mock<IGenericRepository<Transaction>>();
            _mockScheduleRepository = new Mock<IGenericRepository<DriverSchedule>>();

            _sut = new DriverService(
                _mockRequestRepository.Object,
                _mockTransactionRepository.Object,
                _mockScheduleRepository.Object);
        }

        #region CompleteRequestAsync

        [Fact]
        public async Task CompleteRequestAsync_RequestNotFound_ThrowsException()
        {
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest>().BuildMock());

            Func<Task> act = async () => await _sut.CompleteRequestAsync(Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Request not found");
        }

        [Fact]
        public async Task CompleteRequestAsync_AlreadyCompleted_ThrowsException()
        {
            var request = new WastePickupRequest { Id = Guid.NewGuid(), Status = "Completed" };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            Func<Task> act = async () => await _sut.CompleteRequestAsync(request.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Request already completed");
        }

        [Fact]
        public async Task CompleteRequestAsync_DriverNotAssigned_ThrowsException()
        {
            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                Status = "Assigned",
                DriverId = null,
                VendorId = Guid.NewGuid()
            };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            Func<Task> act = async () => await _sut.CompleteRequestAsync(request.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Driver not assigned");
        }

        [Fact]
        public async Task CompleteRequestAsync_VendorNotAssigned_ThrowsException()
        {
            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                Status = "Assigned",
                DriverId = Guid.NewGuid(),
                VendorId = null
            };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            Func<Task> act = async () => await _sut.CompleteRequestAsync(request.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Vendor not assigned");
        }

        [Fact]
        public async Task CompleteRequestAsync_StatusNotAssigned_ThrowsException()
        {
            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                Status = "Pending",
                DriverId = Guid.NewGuid(),
                VendorId = Guid.NewGuid()
            };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            Func<Task> act = async () => await _sut.CompleteRequestAsync(request.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Request is not assigned");
        }

        [Fact]
        public async Task CompleteRequestAsync_ValidAssignedRequest_CalculatesCommissionCorrectly()
        {
            var vendorId = Guid.NewGuid();
            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                Status = "Assigned",
                DriverId = Guid.NewGuid(),
                VendorId = vendorId,
                Price = 100m
            };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            var emptyTransactions = new List<Transaction>().BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(emptyTransactions);

            Transaction? capturedTransaction = null;
            _mockTransactionRepository.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
                .Callback<Transaction>(t => capturedTransaction = t)
                .Returns(Task.CompletedTask);

            WastePickupRequest? capturedRequest = null;
            _mockRequestRepository.Setup(r => r.Update(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r);

            await _sut.CompleteRequestAsync(request.Id);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Status.Should().Be("Completed");

            capturedTransaction.Should().NotBeNull();
            capturedTransaction!.Commission.Should().Be(15m);
            capturedTransaction.VendorAmount.Should().Be(85m);
            capturedTransaction.TotalAmount.Should().Be(100m);
            capturedTransaction.VendorId.Should().Be(vendorId);
        }

        [Fact]
        public async Task CompleteRequestAsync_TransactionAlreadyExists_ThrowsException()
        {
            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                Status = "Assigned",
                DriverId = Guid.NewGuid(),
                VendorId = Guid.NewGuid(),
                Price = 100m
            };
            _mockRequestRepository.Setup(r => r.Query()).Returns(new List<WastePickupRequest> { request }.BuildMock());

            var existingTransactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), RequestId = request.Id }
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(existingTransactions);

            Func<Task> act = async () => await _sut.CompleteRequestAsync(request.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Transaction already exists");
        }

        #endregion

        #region GetMyRequestsAsync

        [Fact]
        public async Task GetMyRequestsAsync_ReturnsOnlyThisDriversRequests()
        {
            var driverAId = Guid.NewGuid();
            var driverBId = Guid.NewGuid();
            var citizen = new User { Id = Guid.NewGuid(), Name = "Ali" };
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest { Id = Guid.NewGuid(), DriverId = driverAId, Citizen = citizen, WasteType = wasteType },
                new WastePickupRequest { Id = Guid.NewGuid(), DriverId = driverBId, Citizen = citizen, WasteType = wasteType },
            }.BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetMyRequestsAsync(driverAId);

            result.Should().HaveCount(1);
        }

        #endregion

        #region GetScheduleAsync

        [Fact]
        public async Task GetScheduleAsync_DriverHasTwoScheduleDays_ReturnsBoth()
        {
            var driverId = Guid.NewGuid();
            var schedules = new List<DriverSchedule>
            {
                new DriverSchedule { Id = Guid.NewGuid(), DriverId = driverId, Area = "Nasr City", Date = DateTime.UtcNow },
                new DriverSchedule { Id = Guid.NewGuid(), DriverId = driverId, Area = "Maadi", Date = DateTime.UtcNow.AddDays(1) },
            }.BuildMock();
            _mockScheduleRepository.Setup(r => r.Query()).Returns(schedules);

            var result = await _sut.GetScheduleAsync(driverId);

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetScheduleAsync_DriverHasNoSchedule_ReturnsEmptyList()
        {
            var emptySchedules = new List<DriverSchedule>().BuildMock();
            _mockScheduleRepository.Setup(r => r.Query()).Returns(emptySchedules);

            var result = await _sut.GetScheduleAsync(Guid.NewGuid());

            result.Should().BeEmpty();
        }

        #endregion
    }
}
