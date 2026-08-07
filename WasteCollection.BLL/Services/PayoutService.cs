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
    public class PayoutService : IPayoutService
    {
        private readonly IGenericRepository<Transaction> _transactionRepository;
        private readonly IGenericRepository<Payout> _payoutRepository;

        public PayoutService(
            IGenericRepository<Transaction> transactionRepository,
            IGenericRepository<Payout> payoutRepository)
        {
            _transactionRepository = transactionRepository;
            _payoutRepository = payoutRepository;
        }

        public async Task<List<PayoutSummaryDTO>> GetPayoutSummaryDTOAsync()
        {
            return await _transactionRepository.Query()
                .GroupBy(t => new
                {
                    t.VendorId,
                    Month = t.CreatedAt.Month,
                    Year = t.CreatedAt.Year
                })
                .Select(g => new PayoutSummaryDTO
                {
                    VendorId = g.Key.VendorId,
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    TotalPayout = g.Sum(x => x.VendorAmount)
                })
                .ToListAsync();
        }

        public async Task<List<PayoutSummaryDTO>> GetPayoutSummaryDTOAsync(Guid vendorId)
        {
            return await _transactionRepository.Query()
                .Where(t => t.VendorId == vendorId)
                .GroupBy(t => new
                {
                    t.VendorId,
                    Month = t.CreatedAt.Month,
                    Year = t.CreatedAt.Year
                })
                .Select(g => new PayoutSummaryDTO
                {
                    VendorId = g.Key.VendorId,
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    TotalPayout = g.Sum(x => x.VendorAmount)
                })
                .ToListAsync();
        }

        public async Task GenerateMonthlyPayoutsAsync()
        {
            var groupedTransactions = await _transactionRepository.Query()
                .GroupBy(t => new
                {
                    t.VendorId,
                    Month = t.CreatedAt.Month,
                    Year = t.CreatedAt.Year
                })
                .ToListAsync();

            foreach (var group in groupedTransactions)
            {
                bool payoutExists = await _payoutRepository.Query().AnyAsync(p =>
                    p.VendorId == group.Key.VendorId &&
                    p.Month == group.Key.Month &&
                    p.Year == group.Key.Year);

                if (payoutExists)
                    continue;

                var payout = new Payout
                {
                    Id = Guid.NewGuid(),
                    VendorId = group.Key.VendorId,
                    Month = group.Key.Month,
                    Year = group.Key.Year,
                    TotalAmount = group.Sum(x => x.VendorAmount),
                    CreatedAt = DateTime.UtcNow
                };

                await _payoutRepository.AddAsync(payout);
            }

            await _payoutRepository.SaveChangesAsync();
        }
    }
}