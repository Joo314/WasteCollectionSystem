using Microsoft.EntityFrameworkCore;
using WasteCollection.BLL.Interfaces;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Repositories;

namespace WasteCollection.BLL.Services
{
    public class RequestService : IRequestService
    {
        private readonly IGenericRepository<WastePickupRequest> _requestRepository;
        private readonly IGenericRepository<WasteType> _wasteTypeRepository;
        private readonly IGenericRepository<PricingRule> _pricingRuleRepository;

        public RequestService(
            IGenericRepository<WastePickupRequest> requestRepository,
            IGenericRepository<WasteType> wasteTypeRepository,
            IGenericRepository<PricingRule> pricingRuleRepository)
        {
            _requestRepository = requestRepository;
            _wasteTypeRepository = wasteTypeRepository;
            _pricingRuleRepository = pricingRuleRepository;
        }

        public async Task CreateRequestAsync(
            Guid citizenId,
            CreateWastePickupRequestDTO dto)
        {
            var wasteType = await _wasteTypeRepository.Query()
                .FirstOrDefaultAsync(x => x.Id == dto.WasteTypeId);

            if (wasteType == null)
                throw new Exception("Waste Type Not Found");

            var pricingRule = await _pricingRuleRepository.Query()
                .FirstOrDefaultAsync(x => x.WasteTypeId == dto.WasteTypeId);

            decimal price = wasteType.BasePricePerKg * Convert.ToDecimal(dto.Weight);

            // NOTE: DistanceFee here is a flat fee from the pricing rule, not a real
            // distance calculation between the citizen and the vendor coordinates.
            if (pricingRule != null)
            {
                price += pricingRule.WeightFee * Convert.ToDecimal(dto.Weight);
                price += pricingRule.DistanceFee;
            }

            var request = new WastePickupRequest
            {
                Id = Guid.NewGuid(),
                CitizenId = citizenId,
                WasteTypeId = dto.WasteTypeId,
                Weight = dto.Weight,
                Location = dto.Location,
                Price = price,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _requestRepository.AddAsync(request);
            await _requestRepository.SaveChangesAsync();
        }

        public async Task<List<WasteTypeDTO>> GetWasteTypesAsync()
        {
            return await _wasteTypeRepository.Query()
                .OrderBy(w => w.Name)
                .Select(w => new WasteTypeDTO
                {
                    Id = w.Id,
                    Name = w.Name,
                    BasePricePerKg = w.BasePricePerKg
                })
                .ToListAsync();
        }

        public async Task<List<WastePickupRequestDTO>> GetMyRequestsAsync(Guid citizenId)
        {
            var requests = await _requestRepository.Query()
                .Where(r => r.CitizenId == citizenId)
                .Include(r => r.WasteType)
                .Include(r => r.Vendor)
                .Include(r => r.Driver)
                .ToListAsync();

            var result = requests.Select(r => new WastePickupRequestDTO
            {
                Id = r.Id,
                WasteTypeName = r.WasteType?.Name,
                Weight = r.Weight,
                Location = r.Location,
                Price = r.Price,
                Status = r.Status,
                VendorName = r.Vendor?.Name,
                DriverName = r.Driver?.Name,
                CreatedAt = r.CreatedAt
            }).ToList();

            return result;
        }
    }
}