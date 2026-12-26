using Microsoft.EntityFrameworkCore;
using WasteCollection.Domain.Entities;
using WasteCollectoin.DAL.Context;

namespace WasteCollection.Api.Data;

public static class DbSeeder
{
    // Applies the migrations, then adds waste types only if there are none
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (await context.WasteTypes.AnyAsync())
            return;

        context.WasteTypes.AddRange(
            new WasteType { Id = Guid.NewGuid(), Name = "Plastic", BasePricePerKg = 3 },
            new WasteType { Id = Guid.NewGuid(), Name = "Paper", BasePricePerKg = 2 },
            new WasteType { Id = Guid.NewGuid(), Name = "Glass", BasePricePerKg = 2.5m },
            new WasteType { Id = Guid.NewGuid(), Name = "Metal", BasePricePerKg = 5 });

        await context.SaveChangesAsync();
    }
}
