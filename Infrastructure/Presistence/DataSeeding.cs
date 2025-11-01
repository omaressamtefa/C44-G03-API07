using DomainLibrary.Contracts;
using DomainLibrary.Models.IdentityModule;
using DomainLibrary.Models.OrderModule;
using DomainLibrary.Models.ProductModule;
using Microsoft.AspNetCore.Identity;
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
    public class DataSeeding(StoreDbContext _dbContext,
        UserManager<ApplicationUser> _userManager,
        RoleManager<IdentityRole> _roleManager)  : IDataSeeding
    {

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
                if (!_dbContext.Set<DeliveryMethod>().Any())
                {
                    var deliveryPath = Path.Combine(dataSeedPath, "delivery.json");

                    if (File.Exists(deliveryPath))
                    {
                        var json = await File.ReadAllTextAsync(deliveryPath);
                        var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(json);

                        if (deliveryMethods != null && deliveryMethods.Count > 0)
                        {
                            await _dbContext.Set<DeliveryMethod>().AddRangeAsync(deliveryMethods);
                            await _dbContext.SaveChangesAsync(); // Don't forget this!

                            Console.WriteLine($"Seeded {deliveryMethods.Count} delivery methods.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"File not found: {deliveryPath}");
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

        public async Task IdentityDataSeedAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        Email = "Mohamed@gmail.com",
                        DisplayName = "Mohamed Aly",
                        UserName = "MohamedAly",
                        PhoneNumber = "01234569874"
                    };

                    var user02 = new ApplicationUser()
                    {
                        Email = "Salma@gmail.com",
                        DisplayName = "Salma Mohamed",
                        UserName = "SalmaMohamed",
                        PhoneNumber = "01165432987"
                    };

                    await _userManager.CreateAsync(user01, "P@ssword");
                    await _userManager.CreateAsync(user02, "P@ssword");

                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                }
            }
            catch (Exception ex)
            {
                // To Do
            }
        }
    }
}
