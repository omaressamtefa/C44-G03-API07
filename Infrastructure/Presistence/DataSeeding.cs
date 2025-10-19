using DomainLibrary.Contracts;
using DomainLibrary.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Presentation.Data.Contexts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _dbContext;

        public DataSeeding(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DataSeedAysnc()
        {
            try
            {
                // Apply pending migrations if any
                if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                // ✅ Set your absolute Shared path here
                var dataSeedPath = @"D:\E-Commerce G03\Shared\DataSeed";

                Console.WriteLine($"🔍 Looking for seed files in: {dataSeedPath}");

                // --- Seed Product Brands ---
                if (!_dbContext.ProductBrands.Any())
                {
                    var brandsPath = Path.Combine(dataSeedPath, "brands.json");
                    if (File.Exists(brandsPath))
                    {
                        var json = await File.ReadAllTextAsync(brandsPath);
                        var brands = JsonSerializer.Deserialize<List<ProductBrand>>(json);
                        if (brands != null && brands.Count > 0)
                        {
                            await _dbContext.ProductBrands.AddRangeAsync(brands);
                            Console.WriteLine($"✅ Seeded {brands.Count} product brands.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ File not found: {brandsPath}");
                    }
                }

                // --- Seed Product Types ---
                if (!_dbContext.ProductTypes.Any())
                {
                    var typesPath = Path.Combine(dataSeedPath, "types.json");
                    if (File.Exists(typesPath))
                    {
                        var json = await File.ReadAllTextAsync(typesPath);
                        var types = JsonSerializer.Deserialize<List<ProductType>>(json);
                        if (types != null && types.Count > 0)
                        {
                            await _dbContext.ProductTypes.AddRangeAsync(types);
                            Console.WriteLine($"✅ Seeded {types.Count} product types.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ File not found: {typesPath}");
                    }
                }

                // --- Seed Products ---
                if (!_dbContext.Products.Any())
                {
                    var productsPath = Path.Combine(dataSeedPath, "products.json");
                    if (File.Exists(productsPath))
                    {
                        var json = await File.ReadAllTextAsync(productsPath);
                        var products = JsonSerializer.Deserialize<List<Product>>(json);
                        if (products != null && products.Count > 0)
                        {
                            await _dbContext.Products.AddRangeAsync(products);
                            Console.WriteLine($"✅ Seeded {products.Count} products.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ File not found: {productsPath}");
                    }
                }

                await _dbContext.SaveChangesAsync();
                Console.WriteLine("🎉 Data seeding completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Data seeding failed: {ex.Message}");
            }
        }
    }
}
