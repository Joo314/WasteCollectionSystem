using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.BLL.Services
{
    public class VendorService : IVendorService
    {
        private readonly IGenericRepository<Vendor> _vendorRepository;
        private readonly IGenericRepository<WastePickupRequest> _requestRepository;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<WasteType> _wasteTypeRepository;
        private readonly IGenericRepository<Truck> _truckRepository;
        private readonly IGenericRepository<Transaction> _transactionRepository;

        public VendorService(
            IGenericRepository<Vendor> vendorRepository,
            IGenericRepository<WastePickupRequest> requestRepository,
            IGenericRepository<User> userRepository,
            IGenericRepository<WasteType> wasteTypeRepository,
            IGenericRepository<Truck> truckRepository,
            IGenericRepository<Transaction> transactionRepository)
        {
            _vendorRepository = vendorRepository;
            _requestRepository = requestRepository;
            _userRepository = userRepository;
            _wasteTypeRepository = wasteTypeRepository;
            _truckRepository = truckRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<Vendor?> GetVendorByUserIdAsync(Guid userId)
        {
            return await _vendorRepository.Query()
                .FirstOrDefaultAsync(v => v.Userid == userId);
        }

        public async Task<List<PendingReuestDTO>> GetPendingRequestsAsync(Guid vendorId)
        {
            var vendor = await _vendorRepository.GetByIdAsync(vendorId);

            if (vendor == null)
                throw new Exception("Vendor not found");

            return await _requestRepository.Query()
                .Where(r =>
                    r.Status == "Pending" &&
                    r.Location != null &&
                    r.Location.ToLower() == vendor.OperatingArea.ToLower())
                .Select(r => new PendingReuestDTO
                {
                    Id = r.Id,
                    CitizenName = r.Citizen.Name,
                    WasteTypeName = r.WasteType.Name,
                    Weight = r.Weight,
                    Location = r.Location,
                    Price = r.Price,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task AssignDriverAsync(Guid requestId, Guid driverId)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
                throw new Exception("Request not found");

            var driver = await _userRepository.GetByIdAsync(driverId);

            if (driver == null)
                throw new Exception("Driver not found");

            if (driver.Role != "Driver")
                throw new Exception("Selected User is not a driver");

            var wasteType = await _wasteTypeRepository.GetByIdAsync(request.WasteTypeId);

            if (wasteType == null)
                throw new Exception("WasteType not found");

            if (wasteType.RequiresSpecialTruck)
            {
                var truck = await _truckRepository.Query()
                    .FirstOrDefaultAsync(t => t.DriverId == driverId);

                if (truck == null)
                    throw new Exception("Driver has no truck assigned");

                if (!truck.IsSpecial)
                    throw new Exception("This waste requires a special truck");
            }

            request.DriverId = driverId;
            request.Status = "Assigned";

            _requestRepository.Update(request);
            await _requestRepository.SaveChangesAsync();
        }

        public async Task<List<DriverDTO>> GetDriversAsync()
        {
            return await _userRepository.Query()
                .Where(u => u.Role == "Driver")
                .OrderBy(u => u.Name)
                .Select(u => new DriverDTO { Id = u.Id, Name = u.Name })
                .ToListAsync();
        }

        public async Task<List<AssignedRequestDTO>> GetAssignedRequestsAsync()
        {
            return await _requestRepository.Query()
                .Where(r => r.Status == "Assigned")
                .Select(r => new AssignedRequestDTO
                {
                    Id = r.Id,
                    CitizenName = r.Citizen.Name,
                    WasteTypeName = r.WasteType.Name,
                    Status = r.Status,
                    Price = r.Price,
                })
                .ToListAsync();
        }

        public async Task AcceptRequestAsync(Guid requestId, Guid vendorId)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
                throw new Exception("Request not found");

            var vendor = await _vendorRepository.GetByIdAsync(vendorId);

            if (vendor == null)
                throw new Exception("Vendor not found");

            request.VendorId = vendorId;

            _requestRepository.Update(request);
            await _requestRepository.SaveChangesAsync();
        }

        public async Task<List<TransactionDTO>> GetTransactionsAsync(Guid vendorId)
        {
            return await _transactionRepository.Query()
                .Where(t => t.VendorId == vendorId)
                .Select(t => new TransactionDTO
                {
                    Id = t.Id,
                    RequestId = t.RequestId,
                    TotalAmount = t.TotalAmount,
                    Commission = t.Commission,
                    VendorAmount = t.VendorAmount,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();
        }
    }
}