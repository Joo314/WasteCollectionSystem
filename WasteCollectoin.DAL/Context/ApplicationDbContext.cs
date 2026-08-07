using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.Entities;

namespace WasteCollectoin.DAL.Context
{
   public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<WasteType> WasteTypes { get; set; }
        public DbSet<WastePickupRequest> WastePickupRequests { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Payout> Payouts { get; set; }
        public DbSet<PricingRule> PricingRules { get; set; }
        public DbSet<DriverSchedule> DriverSchedules { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<WastePickupRequest>()
                  .HasOne(w => w.Citizen)
                  .WithMany(u => u.Requests)
                  .HasForeignKey(w => w.CitizenId)
                  .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WastePickupRequest>()
                .HasOne(w => w.Driver)
                .WithMany(u => u.AssignedRequests)
                .HasForeignKey(w => w.DriverId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Transaction>()
                 .HasOne(t => t.Request)
                 .WithOne(r => r.Transaction)
                 .HasForeignKey<Transaction>(t => t.RequestId)
                 .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Vendor>()
                .HasOne(v => v.User)
                .WithOne(u => u.Vendor)
                .HasForeignKey<Vendor>(v => v.Userid)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Truck>()
                .HasOne(t => t.Vendor)
                .WithMany(v => v.Trucks)
                .HasForeignKey(t => t.VendorId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Truck>()
                .HasOne(t => t.Driver)
                .WithMany()
                .HasForeignKey(t => t.DriverId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WastePickupRequest>()
                .HasOne(w => w.Vendor)
                .WithMany(v => v.Requests)
                .HasForeignKey(w => w.VendorId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<WastePickupRequest>()
                .HasOne(w => w.WasteType)
                .WithMany(wt => wt.Requests)
                .HasForeignKey(w => w.WasteTypeId)
                .OnDelete(DeleteBehavior.Restrict);


        }

    }
}
