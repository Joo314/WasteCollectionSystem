using Microsoft.EntityFrameworkCore;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.BLL.Services
{
    public class DriverScheduleService : IDriverScheduleService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<DriverSchedule> _scheduleRepository;

        public DriverScheduleService(
            IGenericRepository<User> userRepository,
            IGenericRepository<DriverSchedule> scheduleRepository)
        {
            _userRepository = userRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task AddScheduleAsync(CreateDriverScheduleDTO dto)
        {
            var driver = await _userRepository.Query()
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.DriverId &&
                    x.Role == "Driver");

            if (driver == null)
                throw new Exception("Driver not found");

            var schedule = new DriverSchedule
            {
                Id = Guid.NewGuid(),
                DriverId = dto.DriverId,
                Area = dto.Area,
                Date = dto.Date
            };

            await _scheduleRepository.AddAsync(schedule);
            await _scheduleRepository.SaveChangesAsync();
        }

        public async Task<List<DriverScheduleDTO>> GetSchedulesAsync()
        {
            return await _scheduleRepository.Query()
                .Select(x => new DriverScheduleDTO
                {
                    Area = x.Area,
                    Date = x.Date
                })
                .ToListAsync();
        }
    }
}