using Moq;
using FluentAssertions;
using MockQueryable.Moq;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.Tests
{
    public class DriverScheduleServiceTests
    {
        private readonly Mock<IGenericRepository<DriverSchedule>> _mockScheduleRepository;
        private readonly Mock<IGenericRepository<User>> _mockUserRepository;
        private readonly DriverScheduleService _sut;

        public DriverScheduleServiceTests()
        {
            _mockScheduleRepository = new Mock<IGenericRepository<DriverSchedule>>();
            _mockUserRepository = new Mock<IGenericRepository<User>>();

            _sut = new DriverScheduleService(_mockScheduleRepository.Object, _mockUserRepository.Object);
        }

        #region AddScheduleAsync

        [Fact]
        public async Task AddScheduleAsync_DriverIdNotFound_ThrowsException()
        {
            var emptyUsers = new List<User>().BuildMock();
            _mockUserRepository.Setup(r => r.Query()).Returns(emptyUsers);

            var dto = new CreateDriverScheduleDTO { DriverId = Guid.NewGuid(), Area = "Nasr City", Date = DateTime.UtcNow };

            Func<Task> act = async () => await _sut.AddScheduleAsync(dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Driver not found");
        }

        [Fact]
        public async Task AddScheduleAsync_UserExistsButNotDriverRole_ThrowsException()
        {
            var userId = Guid.NewGuid();
            var users = new List<User>
            {
                new User { Id = userId, Role = "Citizen" }
            }.BuildMock();
            _mockUserRepository.Setup(r => r.Query()).Returns(users);

            var dto = new CreateDriverScheduleDTO { DriverId = userId, Area = "Nasr City", Date = DateTime.UtcNow };

            Func<Task> act = async () => await _sut.AddScheduleAsync(dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Driver not found");
        }

        [Fact]
        public async Task AddScheduleAsync_ValidDriver_AddsScheduleSuccessfully()
        {
            var driverId = Guid.NewGuid();
            var users = new List<User>
            {
                new User { Id = driverId, Role = "Driver" }
            }.BuildMock();
            _mockUserRepository.Setup(r => r.Query()).Returns(users);

            var dto = new CreateDriverScheduleDTO { DriverId = driverId, Area = "Nasr City", Date = DateTime.UtcNow };

            await _sut.AddScheduleAsync(dto);

            _mockScheduleRepository.Verify(r => r.AddAsync(It.IsAny<DriverSchedule>()), Times.Once);
            _mockScheduleRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        #endregion

        #region GetSchedulesAsync

        [Fact]
        public async Task GetSchedulesAsync_ReturnsAllSchedules()
        {
            var driver = new User { Id = Guid.NewGuid(), Name = "Ali", Role = "Driver" };
            var schedules = new List<DriverSchedule>
            {
                new DriverSchedule { Id = Guid.NewGuid(), DriverId = driver.Id, Driver = driver, Area = "Nasr City", Date = DateTime.UtcNow },
                new DriverSchedule { Id = Guid.NewGuid(), DriverId = driver.Id, Driver = driver, Area = "Maadi", Date = DateTime.UtcNow.AddDays(1) },
            }.BuildMock();
            _mockScheduleRepository.Setup(r => r.Query()).Returns(schedules);

            var result = await _sut.GetSchedulesAsync();

            result.Should().HaveCount(2);
        }

        #endregion
    }
}
