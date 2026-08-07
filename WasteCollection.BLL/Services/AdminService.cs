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
    public class AdminService : IAdmin_Service
    {
        private readonly IGenericRepository<Transaction> _transactionRepository;

        public AdminService(IGenericRepository<Transaction> transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        // NOTE: there is no "Admin" role in the current User.Role values
        // (Citizen, VendorAdmin, Driver).
        public async Task<List<TransactionDTO>> GetTransactionsAsync()
        {
            return await _transactionRepository.Query()
                .Select(t => new TransactionDTO
                {
                    Id = t.Id,
                    RequestId = t.RequestId,
                    TotalAmount = t.TotalAmount,
                    Commission = t.Commission,
                    VendorAmount = t.VendorAmount,
                    CreatedAt = t.CreatedAt,
                })
                .ToListAsync();
        }
    }
}