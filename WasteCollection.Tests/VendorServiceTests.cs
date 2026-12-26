using Moq;
using FluentAssertions;
using MockQueryable;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class VendorServiceTests
    {
        private readonly Mock<IGenericRepository<Vendor>> _mockVendorRepository;
        private readonly Mock<IGenericRepository<WastePickupRequest>> _mockRequestRepository;
        private readonly Mock<IGenericRepository<User>> _mockUserRepository;
        private readonly Mock<IGenericRepository<WasteType>> _mockWasteTypeRepository;
        private readonly Mock<IGenericRepository<Truck>> _mockTruckRepository;
        private readonly Mock<IGenericRepository<Transaction>> _mockTransactionRepository;
        private readonly VendorService _sut;

        public VendorServiceTests()
        {
            _mockVendorRepository = new Mock<IGenericRepository<Vendor>>();
            _mockRequestRepository = new Mock<IGenericRepository<WastePickupRequest>>();
            _mockUserRepository = new Mock<IGenericRepository<User>>();
            _mockWasteTypeRepository = new Mock<IGenericRepository<WasteType>>();
            _mockTruckRepository = new Mock<IGenericRepository<Truck>>();
            _mockTransactionRepository = new Mock<IGenericRepository<Transaction>>();

            _sut = new VendorService(
                _mockVendorRepository.Object,
                _mockRequestRepository.Object,
                _mockUserRepository.Object,
                _mockWasteTypeRepository.Object,
                _mockTruckRepository.Object,
                _mockTransactionRepository.Object);
        }

        [Fact]
        public async Task GetDriversAsync_ReturnsOnlyDrivers()
        {
            var driver = new User { Id = Guid.NewGuid(), Name = "Omar", Role = "Driver" };
            var users = new List<User>
            {
                driver,
                new User { Id = Guid.NewGuid(), Name = "Mona", Role = "Citizen" }
            }.BuildMock();
            _mockUserRepository.Setup(r => r.Query()).Returns(users);

            var result = await _sut.GetDriversAsync();

            result.Should().ContainSingle();
            result[0].Id.Should().Be(driver.Id);
        }

        #region GetVendorByUserIdAsync

        [Fact]
        public async Task GetVendorByUserIdAsync_UserHasVendor_ReturnsVendor()
        {
            var userId = Guid.NewGuid();
            var vendor = new Vendor { Id = Guid.NewGuid(), Userid = userId, Name = "Green Vendor", OperatingArea = "Nasr City" };
            var vendors = new List<Vendor> { vendor }.BuildMock();
            _mockVendorRepository.Setup(r => r.Query()).Returns(vendors);

            var result = await _sut.GetVendorByUserIdAsync(userId);

            result.Should().NotBeNull();
            result!.Id.Should().Be(vendor.Id);
        }

        [Fact]
        public async Task GetVendorByUserIdAsync_UserHasNoVendor_ReturnsNull()
        {
            var emptyVendors = new List<Vendor>().BuildMock();
            _mockVendorRepository.Setup(r => r.Query()).Returns(emptyVendors);

            var result = await _sut.GetVendorByUserIdAsync(Guid.NewGuid());

            result.Should().BeNull();
        }

        #endregion

        #region GetPendingRequestsAsync

        [Fact]
        public async Task GetPendingRequestsAsync_VendorNotFound_ThrowsException()
        {
            _mockVendorRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Vendor?)null);

            Func<Task> act = async () => await _sut.GetPendingRequestsAsync(Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Vendor not found");
        }

        [Fact]
        public async Task GetPendingRequestsAsync_PendingRequestInSameArea_ReturnsRequest()
        {
            var vendorId = Guid.NewGuid();
            var vendor = new Vendor { Id = vendorId, OperatingArea = "Nasr City" };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

            var citizen = new User { Id = Guid.NewGuid(), Name = "Ali" };
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest
                {
                    Id = Guid.NewGuid(), Status = "Pending", Location = "Nasr City",
                    Citizen = citizen, WasteType = wasteType
                }
            }.BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetPendingRequestsAsync(vendorId);

            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetPendingRequestsAsync_RequestInDifferentArea_DoesNotReturn()
        {
            var vendorId = Guid.NewGuid();
            var vendor = new Vendor { Id = vendorId, OperatingArea = "Nasr City" };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

            var citizen = new User { Id = Guid.NewGuid(), Name = "Ali" };
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest
                {
                    Id = Guid.NewGuid(), Status = "Pending", Location = "Maadi",
                    Citizen = citizen, WasteType = wasteType
                }
            }.BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetPendingRequestsAsync(vendorId);

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetPendingRequestsAsync_RequestNotPendingStatus_DoesNotReturn()
        {
            var vendorId = Guid.NewGuid();
            var vendor = new Vendor { Id = vendorId, OperatingArea = "Nasr City" };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

            var citizen = new User { Id = Guid.NewGuid(), Name = "Ali" };
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest
                {
                    Id = Guid.NewGuid(), Status = "Completed", Location = "Nasr City",
                    Citizen = citizen, WasteType = wasteType
                }
            }.BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetPendingRequestsAsync(vendorId);

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetPendingRequestsAsync_AreaCaseInsensitive_ReturnsRequest()
        {
            var vendorId = Guid.NewGuid();
            var vendor = new Vendor { Id = vendorId, OperatingArea = "nasr city" };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

            var citizen = new User { Id = Guid.NewGuid(), Name = "Ali" };
            var wasteType = new WasteType { Id = Guid.NewGuid(), Name = "Plastic" };

            var requests = new List<WastePickupRequest>
            {
                new WastePickupRequest
                {
                    Id = Guid.NewGuid(), Status = "Pending", Location = "Nasr City",
                    Citizen = citizen, WasteType = wasteType
                }
            }.BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(requests);

            var result = await _sut.GetPendingRequestsAsync(vendorId);

            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetPendingRequestsAsync_NoPendingRequests_ReturnsEmptyList()
        {
            var vendorId = Guid.NewGuid();
            var vendor = new Vendor { Id = vendorId, OperatingArea = "Nasr City" };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

            var emptyRequests = new List<WastePickupRequest>().BuildMock();
            _mockRequestRepository.Setup(r => r.Query()).Returns(emptyRequests);

            var result = await _sut.GetPendingRequestsAsync(vendorId);

            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        #endregion

        #region AssignDriverAsync

        [Fact]
        public async Task AssignDriverAsync_RequestNotFound_ThrowsException()
        {
            _mockRequestRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((WastePickupRequest?)null);

            Func<Task> act = async () => await _sut.AssignDriverAsync(Guid.NewGuid(), Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Request not found");
        }

        [Fact]
        public async Task AssignDriverAsync_DriverNotFound_ThrowsException()
        {
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = Guid.NewGuid() };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);
            _mockUserRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((User?)null);

            Func<Task> act = async () => await _sut.AssignDriverAsync(request.Id, Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Driver not found");
        }

        [Fact]
        public async Task AssignDriverAsync_UserNotDriverRole_ThrowsException()
        {
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = Guid.NewGuid() };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var citizen = new User { Id = Guid.NewGuid(), Role = "Citizen" };
            _mockUserRepository.Setup(r => r.GetByIdAsync(citizen.Id)).ReturnsAsync(citizen);

            Func<Task> act = async () => await _sut.AssignDriverAsync(request.Id, citizen.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Selected User is not a driver");
        }

        [Fact]
        public async Task AssignDriverAsync_SpecialTruckRequired_DriverHasNoTruck_ThrowsException()
        {
            var wasteTypeId = Guid.NewGuid();
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = wasteTypeId };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var driver = new User { Id = Guid.NewGuid(), Role = "Driver" };
            _mockUserRepository.Setup(r => r.GetByIdAsync(driver.Id)).ReturnsAsync(driver);

            var wasteType = new WasteType { Id = wasteTypeId, RequiresSpecialTruck = true };
            _mockWasteTypeRepository.Setup(r => r.GetByIdAsync(wasteTypeId)).ReturnsAsync(wasteType);

            var emptyTrucks = new List<Truck>().BuildMock();
            _mockTruckRepository.Setup(r => r.Query()).Returns(emptyTrucks);

            Func<Task> act = async () => await _sut.AssignDriverAsync(request.Id, driver.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("Driver has no truck assigned");
        }

        [Fact]
        public async Task AssignDriverAsync_SpecialTruckRequired_TruckNotSpecial_ThrowsException()
        {
            var wasteTypeId = Guid.NewGuid();
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = wasteTypeId };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var driver = new User { Id = Guid.NewGuid(), Role = "Driver" };
            _mockUserRepository.Setup(r => r.GetByIdAsync(driver.Id)).ReturnsAsync(driver);

            var wasteType = new WasteType { Id = wasteTypeId, RequiresSpecialTruck = true };
            _mockWasteTypeRepository.Setup(r => r.GetByIdAsync(wasteTypeId)).ReturnsAsync(wasteType);

            var trucks = new List<Truck>
            {
                new Truck { Id = Guid.NewGuid(), DriverId = driver.Id, IsSpecial = false }
            }.BuildMock();
            _mockTruckRepository.Setup(r => r.Query()).Returns(trucks);

            Func<Task> act = async () => await _sut.AssignDriverAsync(request.Id, driver.Id);

            await act.Should().ThrowAsync<Exception>().WithMessage("This waste requires a special truck");
        }

        [Fact]
        public async Task AssignDriverAsync_SpecialTruckRequired_ValidTruck_AssignsSuccessfully()
        {
            var wasteTypeId = Guid.NewGuid();
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = wasteTypeId };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var driver = new User { Id = Guid.NewGuid(), Role = "Driver" };
            _mockUserRepository.Setup(r => r.GetByIdAsync(driver.Id)).ReturnsAsync(driver);

            var wasteType = new WasteType { Id = wasteTypeId, RequiresSpecialTruck = true };
            _mockWasteTypeRepository.Setup(r => r.GetByIdAsync(wasteTypeId)).ReturnsAsync(wasteType);

            var trucks = new List<Truck>
            {
                new Truck { Id = Guid.NewGuid(), DriverId = driver.Id, IsSpecial = true }
            }.BuildMock();
            _mockTruckRepository.Setup(r => r.Query()).Returns(trucks);

            WastePickupRequest? capturedRequest = null;
            _mockRequestRepository.Setup(r => r.Update(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r);

            await _sut.AssignDriverAsync(request.Id, driver.Id);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Status.Should().Be("Assigned");
            capturedRequest.DriverId.Should().Be(driver.Id);
        }

        [Fact]
        public async Task AssignDriverAsync_NoSpecialTruckRequired_AssignsSuccessfully()
        {
            var wasteTypeId = Guid.NewGuid();
            var request = new WastePickupRequest { Id = Guid.NewGuid(), WasteTypeId = wasteTypeId };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var driver = new User { Id = Guid.NewGuid(), Role = "Driver" };
            _mockUserRepository.Setup(r => r.GetByIdAsync(driver.Id)).ReturnsAsync(driver);

            var wasteType = new WasteType { Id = wasteTypeId, RequiresSpecialTruck = false };
            _mockWasteTypeRepository.Setup(r => r.GetByIdAsync(wasteTypeId)).ReturnsAsync(wasteType);

            WastePickupRequest? capturedRequest = null;
            _mockRequestRepository.Setup(r => r.Update(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r);

            await _sut.AssignDriverAsync(request.Id, driver.Id);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Status.Should().Be("Assigned");

            _mockTruckRepository.Verify(r => r.Query(), Times.Never);
        }

        #endregion

        #region GetTransactionsAsync

        [Fact]
        public async Task GetTransactionsAsync_ReturnsOnlyThisVendorsTransactions()
        {
            var vendorAId = Guid.NewGuid();
            var vendorBId = Guid.NewGuid();

            var transactions = new List<Transaction>
            {
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorAId, TotalAmount = 100, Commission = 15, VendorAmount = 85 },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorAId, TotalAmount = 200, Commission = 30, VendorAmount = 170 },
                new Transaction { Id = Guid.NewGuid(), VendorId = vendorBId, TotalAmount = 50, Commission = 7.5m, VendorAmount = 42.5m },
            }.BuildMock();
            _mockTransactionRepository.Setup(r => r.Query()).Returns(transactions);

            var result = await _sut.GetTransactionsAsync(vendorAId);

            result.Should().HaveCount(2);
        }

        #endregion

        #region AcceptRequestAsync

        [Fact]
        public async Task AcceptRequestAsync_RequestNotFound_ThrowsException()
        {
            _mockRequestRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((WastePickupRequest?)null);

            Func<Task> act = async () => await _sut.AcceptRequestAsync(Guid.NewGuid(), Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Request not found");
        }

        [Fact]
        public async Task AcceptRequestAsync_VendorNotFound_ThrowsException()
        {
            var request = new WastePickupRequest { Id = Guid.NewGuid() };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);
            _mockVendorRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Vendor?)null);

            Func<Task> act = async () => await _sut.AcceptRequestAsync(request.Id, Guid.NewGuid());

            await act.Should().ThrowAsync<Exception>().WithMessage("Vendor not found");
        }

        [Fact]
        public async Task AcceptRequestAsync_ValidData_UpdatesRequestVendorId()
        {
            var request = new WastePickupRequest { Id = Guid.NewGuid() };
            _mockRequestRepository.Setup(r => r.GetByIdAsync(request.Id)).ReturnsAsync(request);

            var vendor = new Vendor { Id = Guid.NewGuid() };
            _mockVendorRepository.Setup(r => r.GetByIdAsync(vendor.Id)).ReturnsAsync(vendor);

            WastePickupRequest? capturedRequest = null;
            _mockRequestRepository.Setup(r => r.Update(It.IsAny<WastePickupRequest>()))
                .Callback<WastePickupRequest>(r => capturedRequest = r);

            await _sut.AcceptRequestAsync(request.Id, vendor.Id);

            capturedRequest.Should().NotBeNull();
            capturedRequest!.VendorId.Should().Be(vendor.Id);
        }

        #endregion
    }
}
