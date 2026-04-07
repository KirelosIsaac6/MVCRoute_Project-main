using Microsoft.Extensions.Logging;
using Store.Data.Context;
using Store.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Repositories
{
    public class StoreContextSeed
    {
        public static async Task SeedAsync(StoreDbContext context ,ILoggerFactory loggerFactory)
        {
            try
            {
                if (context.ProductBrands != null && !context.ProductBrands.Any())
                {
                    var brandsData = File.ReadAllText("../Store.Repositories/SeedData/brands.json");
                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                    if(brandsData != null && brands != null )
                    {
                        foreach ( var brand in brands )
                            await context.ProductBrands.AddAsync(brand);
                        await context.SaveChangesAsync();
                    }
                }
                if (context.ProductTypes != null && !context.ProductTypes.Any())
                {
                    var typesData = File.ReadAllText("../Store.Repositories/SeedData/types.json");
                    var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);
                    if (typesData != null && types != null)
                    {
                        foreach (var type in types)
                            await context.ProductTypes.AddAsync(type);
                        await context.SaveChangesAsync();
                    }
                }

                if (context.Products != null && !context.Products.Any())
                {
                    var productsData = File.ReadAllText("../Store.Repositories/SeedData/products.json");
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    if (productsData != null && products != null)
                    {
                        foreach (var product in products)
                            await context.Products.AddAsync(product);
                        await context.SaveChangesAsync();
                    }
                }
                if (context.DeliveryMethods != null && !context.DeliveryMethods.Any())
                {
                    var deliveryMethodsData = File.ReadAllText("../Store.Repositories/SeedData/delivery.json");
                    var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryMethodsData);
                    if (deliveryMethodsData != null && deliveryMethods != null)
                    {
                        foreach (var deliveryMethod in deliveryMethods)
                            await context.DeliveryMethods.AddAsync(deliveryMethod);
                        await context.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex) 
            {
                var logger = loggerFactory.CreateLogger<StoreContextSeed>();
                logger.LogError(ex.Message);
            }

        }
    }
}
