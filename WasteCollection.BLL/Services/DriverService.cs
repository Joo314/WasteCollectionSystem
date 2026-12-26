using Microsoft.EntityFrameworkCore;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.BLL.Services
{
    public class DriverService : IDriverService
    {
        private readonly IGenericRepository<WastePickupRequest> _requestRepository;
        private readonly IGenericRepository<Transaction> _transactionRepository;
        private readonly IGenericRepository<DriverSchedule> _scheduleRepository;

        public DriverService(
            IGenericRepository<WastePickupRequest> requestRepository,
            IGenericRepository<Transaction> transactionRepository,
            IGenericRepository<DriverSchedule> scheduleRepository)
        {
            _requestRepository = requestRepository;
            _transactionRepository = transactionRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task<List<DriverRequestDTO>> GetMyRequestsAsync(Guid driverId)
        {
            return await _requestRepository.Query()
                .Where(r => r.DriverId == driverId)
                .Select(r => new DriverRequestDTO
                {
                    Id = r.Id,
                    CitizenName = r.Citizen.Name,
                    WasteTypeName = r.WasteType.Name,
                    Weight = r.Weight,
                    Location = r.Location,
                    Price = r.Price,
                    Status = r.Status
                })
                .ToListAsync();
        }

        public async Task CompleteRequestAsync(Guid requestId)
        {
            var request = await _requestRepository.Query()
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
                throw new Exception("Request not found");

            if (request.Status == "Completed")
                throw new Exception("Request already completed");

            if (request.DriverId == null)
                throw new Exception("Driver not assigned");

            if (request.VendorId == null)
                throw new Exception("Vendor not assigned");

            if (request.Status != "Assigned")
                throw new Exception("Request is not assigned");

            var existingTransaction = await _transactionRepository.Query()
                .FirstOrDefaultAsync(t => t.RequestId == requestId);

            if (existingTransaction != null)
                throw new Exception("Transaction already exists");

            request.Status = "Completed";

            decimal commission = Math.Round(request.Price * 0.15m, 2);
            decimal vendorAmount = request.Price - commission;

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                RequestId = request.Id,
                TotalAmount = request.Price,
                Commission = commission,
                VendorAmount = vendorAmount,
                VendorId = request.VendorId.Value,
                CreatedAt = DateTime.UtcNow
            };

            _requestRepository.Update(request);
            await _transactionRepository.AddAsync(transaction);

            await _transactionRepository.SaveChangesAsync();
        }

        public async Task<List<DriverScheduleDTO>> GetScheduleAsync(Guid driverId)
        {
            return await _scheduleRepository.Query()
                .Where(s => s.DriverId == driverId)
                .Select(s => new DriverScheduleDTO
                {
                    Area = s.Area,
                    Date = s.Date
                })
                .ToListAsync();
        }
    }
}