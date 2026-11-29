using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Data.Seed;

public static class DemoCatalogSeeder
{
    private const string DemoSupplierEmail = "demo-supplier@sila.example.invalid";
    private const string DemoSupplierName = "SILA Demo Textiles";
    private const string DemoFactoryEmail = "demo-factory@sila.example.invalid";
    private const string DemoFactoryPassword = "Factory@123456";
    private const string DemoFactoryName = "SILA Demo Factory";

    private static readonly (string Name, string Category, string Description, string Unit, decimal Price, int Stock)[] Listings =
    [
        ("Cotton Poplin", "Fabric", "Smooth, breathable cotton poplin for shirts and light garments.", "meter", 210m, 1200),
        ("Linen Blend", "Fabric", "Textured linen blend suitable for summer collections.", "meter", 340m, 650),
        ("Cotton Canvas", "Fabric", "Durable medium-weight canvas for bags and workwear.", "meter", 260m, 800),
        ("Recycled Polyester Thread", "Thread", "Strong recycled polyester sewing thread, 5000 m cone.", "cone", 95m, 180),
        ("Metal Zipper 20 cm", "Trims", "Nickel-free metal zipper with a smooth locking slider.", "piece", 18m, 4000),
        ("Natural Indigo Dye", "Dye", "Concentrated natural indigo dye for textile use.", "kg", 520m, 90)
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DemoCatalogSeeder");
        try
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var user = await userManager.FindByEmailAsync(DemoSupplierEmail);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = DemoSupplierEmail,
                    Email = DemoSupplierEmail,
                    EmailConfirmed = false,
                    FullName = "SILA Sample Supplier"
                };
                var result = await userManager.CreateAsync(user);
                if (!result.Succeeded)
                {
                    logger.LogError("Could not create the catalog sample owner: {Errors}",
                        string.Join(", ", result.Errors.Select(error => error.Description)));
                    return;
                }
            }

            var supplier = await context.Organizations.SingleOrDefaultAsync(organization => organization.OwnerUserId == user.Id);
            if (supplier is null)
            {
                supplier = new Organization
                {
                    OwnerUserId = user.Id,
                    Type = OrganizationType.Supplier,
                    Name = DemoSupplierName,
                    City = "Cairo",
                    ContactPhone = "01000000000",
                    VerificationStatus = VerificationStatus.Verified
                };
                context.Organizations.Add(supplier);
                await context.SaveChangesAsync();
            }

            foreach (var sample in Listings)
            {
                var exists = await context.MaterialListings.AnyAsync(listing =>
                    listing.SupplierOrganizationId == supplier.Id && listing.Name == sample.Name);
                if (exists)
                    continue;

                context.MaterialListings.Add(new MaterialListing
                {
                    SupplierOrganizationId = supplier.Id,
                    Name = sample.Name,
                    Category = sample.Category,
                    Description = sample.Description,
                    Unit = sample.Unit,
                    UnitPrice = sample.Price,
                    AvailableQuantity = sample.Stock,
                    IsActive = true
                });
            }

            await context.SaveChangesAsync();

            if (!await roleManager.RoleExistsAsync(DbSeeder.RoleFactory))
                await roleManager.CreateAsync(new IdentityRole(DbSeeder.RoleFactory));

            var factoryUser = await userManager.FindByEmailAsync(DemoFactoryEmail);
            if (factoryUser is null)
            {
                factoryUser = new ApplicationUser
                {
                    UserName = DemoFactoryEmail,
                    Email = DemoFactoryEmail,
                    EmailConfirmed = true,
                    FullName = "SILA Sample Factory"
                };
                var result = await userManager.CreateAsync(factoryUser, DemoFactoryPassword);
                if (!result.Succeeded)
                {
                    logger.LogError("Could not create the demo factory account: {Errors}",
                        string.Join(", ", result.Errors.Select(error => error.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(factoryUser, DbSeeder.RoleFactory))
                await userManager.AddToRoleAsync(factoryUser, DbSeeder.RoleFactory);

            if (!await context.Organizations.AnyAsync(organization => organization.OwnerUserId == factoryUser.Id))
            {
                context.Organizations.Add(new Organization
                {
                    OwnerUserId = factoryUser.Id,
                    Type = OrganizationType.Factory,
                    Name = DemoFactoryName,
                    City = "10th of Ramadan",
                    ContactPhone = "01000000001",
                    VerificationStatus = VerificationStatus.Verified,
                    Description = "Sample verified garment factory for testing manufacturing requests."
                });
                await context.SaveChangesAsync();
            }

            logger.LogInformation("Ensured the sample material catalog is available.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not seed the sample material catalog.");
        }
    }
}
