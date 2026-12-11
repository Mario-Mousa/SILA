using Microsoft.Extensions.Logging.Abstractions;
using SILA.Tests.Common;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Exceptions;
using SILA.Web.Services.Implementations;
using Xunit;

namespace SILA.Tests.BusinessRules;

public sealed class SubscriptionTests
{
    [Fact]
    public async Task FreeSupplier_ExceedingActiveListingQuota_ThrowsQuotaExceeded_AndProSucceeds()
    {
        var connStr = TestDatabaseHelper.CreateUniqueConnectionString();
        try
        {
            await using var context = await TestDatabaseHelper.CreateDatabaseAsync(connStr);

            var user = new ApplicationUser { Id = "sup-quota-1", UserName = "supq@test.com", Email = "supq@test.com", FullName = "Quota Supplier" };
            var org = new Organization
            {
                OwnerUserId = user.Id,
                Type = OrganizationType.Supplier,
                Name = "Quota Fabrics",
                City = "Cairo",
                ContactPhone = "01000000001",
                VerificationStatus = VerificationStatus.Verified,
                SubscriptionPlan = SubscriptionPlan.Free
            };
            context.Users.Add(user);
            context.Organizations.Add(org);
            await context.SaveChangesAsync();

            var listingService = new MaterialListingService(context, NullLogger<MaterialListingService>.Instance);

            for (var i = 1; i <= SubscriptionService.FreeMaxActiveListings; i++)
            {
                await listingService.CreateListingAsync(new MaterialListing
                {
                    SupplierOrganizationId = org.Id,
                    Name = $"Fabric {i}",
                    Category = "Cotton",
                    Unit = "Meter",
                    UnitPrice = 100m,
                    AvailableQuantity = 50
                });
            }

            await Assert.ThrowsAsync<QuotaExceededException>(() => listingService.CreateListingAsync(new MaterialListing
            {
                SupplierOrganizationId = org.Id,
                Name = "Fabric 4",
                Category = "Cotton",
                Unit = "Meter",
                UnitPrice = 100m,
                AvailableQuantity = 50
            }));

            org.SubscriptionPlan = SubscriptionPlan.Pro;
            org.SubscriptionExpiresAt = DateTime.UtcNow.AddDays(30);
            await context.SaveChangesAsync();

            var fourthListing = await listingService.CreateListingAsync(new MaterialListing
            {
                SupplierOrganizationId = org.Id,
                Name = "Fabric 4",
                Category = "Cotton",
                Unit = "Meter",
                UnitPrice = 100m,
                AvailableQuantity = 50
            });

            Assert.True(fourthListing.Id > 0);
        }
        finally
        {
            await TestDatabaseHelper.DestroyDatabaseAsync(connStr);
        }
    }

    [Fact]
    public async Task FreeBrand_ExceedingOpenRequestQuota_ThrowsQuotaExceeded_AndProSucceeds()
    {
        var connStr = TestDatabaseHelper.CreateUniqueConnectionString();
        try
        {
            await using var context = await TestDatabaseHelper.CreateDatabaseAsync(connStr);

            var brandUser = new ApplicationUser { Id = "br-quota-1", UserName = "brq@test.com", Email = "brq@test.com", FullName = "Quota Brand" };
            var factoryUser = new ApplicationUser { Id = "fac-quota-1", UserName = "facq@test.com", Email = "facq@test.com", FullName = "Quota Factory" };
            var brand = new Organization
            {
                OwnerUserId = brandUser.Id,
                Type = OrganizationType.Brand,
                Name = "Quota Brand Co",
                City = "Cairo",
                ContactPhone = "01000000002",
                VerificationStatus = VerificationStatus.Verified,
                SubscriptionPlan = SubscriptionPlan.Free
            };
            var factory = new Organization
            {
                OwnerUserId = factoryUser.Id,
                Type = OrganizationType.Factory,
                Name = "Quota Factory Co",
                City = "Giza",
                ContactPhone = "01000000003",
                VerificationStatus = VerificationStatus.Verified
            };
            context.Users.AddRange(brandUser, factoryUser);
            context.Organizations.AddRange(brand, factory);
            await context.SaveChangesAsync();

            var historyService = new TestStatusHistoryService(context);
            var notificationService = new NotificationService(context);
            var requestService = new ManufacturingRequestService(context, historyService, notificationService);

            for (var i = 1; i <= SubscriptionService.FreeMaxOpenManufacturingRequests; i++)
            {
                await requestService.CreateRequestAsync(
                    brand.Id, factory.Id, $"Shirt {i}", "Standard cut and stitch", "100% Cotton", 100, 150m, actorUserId: brandUser.Id);
            }

            await Assert.ThrowsAsync<QuotaExceededException>(() => requestService.CreateRequestAsync(
                brand.Id, factory.Id, "Shirt 4", "Standard cut and stitch", "100% Cotton", 100, 150m, actorUserId: brandUser.Id));

            brand.SubscriptionPlan = SubscriptionPlan.Pro;
            brand.SubscriptionExpiresAt = DateTime.UtcNow.AddDays(30);
            await context.SaveChangesAsync();

            var fourthRequest = await requestService.CreateRequestAsync(
                brand.Id, factory.Id, "Shirt 4", "Standard cut and stitch", "100% Cotton", 100, 150m, actorUserId: brandUser.Id);

            Assert.True(fourthRequest.Id > 0);
        }
        finally
        {
            await TestDatabaseHelper.DestroyDatabaseAsync(connStr);
        }
    }

    [Fact]
    public async Task UpgradeRequest_AdminApproval_ActivatesProPlanAndNotifiesOwner()
    {
        var connStr = TestDatabaseHelper.CreateUniqueConnectionString();
        try
        {
            await using var context = await TestDatabaseHelper.CreateDatabaseAsync(connStr);

            var user = new ApplicationUser { Id = "upg-user-1", UserName = "upg@test.com", Email = "upg@test.com", FullName = "Upgrade Owner" };
            var org = new Organization
            {
                OwnerUserId = user.Id,
                Type = OrganizationType.Factory,
                Name = "Upgrade Factory",
                City = "Alexandria",
                ContactPhone = "01000000004",
                VerificationStatus = VerificationStatus.Verified,
                SubscriptionPlan = SubscriptionPlan.Free
            };
            context.Users.Add(user);
            context.Organizations.Add(org);
            await context.SaveChangesAsync();

            var notificationService = new NotificationService(context);
            var subscriptionService = new SubscriptionService(context, notificationService, NullLogger<SubscriptionService>.Instance);

            var upgradeReq = await subscriptionService.SubmitUpgradeRequestAsync(org.Id, SubscriptionPlan.Pro, "INSTAPAY-778899", "Monthly Pro");
            Assert.Equal(SubscriptionUpgradeStatus.Pending, upgradeReq.Status);

            var approved = await subscriptionService.ApproveUpgradeRequestAsync(upgradeReq.Id, "Payment verified");
            Assert.True(approved);

            var updatedOrg = await context.Organizations.FindAsync(org.Id);
            Assert.NotNull(updatedOrg);
            Assert.Equal(SubscriptionPlan.Pro, updatedOrg!.SubscriptionPlan);
            Assert.NotNull(updatedOrg.SubscriptionExpiresAt);
            Assert.True(updatedOrg.SubscriptionExpiresAt!.Value > DateTime.UtcNow.AddDays(25));

            var unreadCount = await notificationService.GetUnreadCountAsync(user.Id);
            Assert.Equal(1, unreadCount);
        }
        finally
        {
            await TestDatabaseHelper.DestroyDatabaseAsync(connStr);
        }
    }
}
