using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;



using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Seeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);

                var seedroot = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmptyAsync<ProductBrand>(seedroot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType>(seedroot, "types.json", ct);
                await SeedIfEmptyAsync<Product>(seedroot, "products.json", ct);
                await SeedIfEmptyAsync<DeliveryMethod>(seedroot, "delivery.json", ct);

                await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Catalog Data Seeding Failds");
                throw;
            }
        }
        private async Task SeedIfEmptyAsync<T>(string root, string FileName, CancellationToken ct = default) where T : class
        {
            if (await dbContext.Set<T>().AnyAsync(ct)) return;
            var path = Path.Combine(root, FileName);
            if(!File.Exists(path))
            {
                logger.LogWarning("Seed File Not Fount : {Path}",path);
                return;
            }
            await using var stream = File.OpenRead(path);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);

            if (items?.Count>0)
            {
                await dbContext.Set<T>().AddRangeAsync(items, ct);
            }
        }
    }
}
