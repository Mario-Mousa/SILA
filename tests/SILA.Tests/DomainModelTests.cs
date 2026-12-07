using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Tests;

public class DomainModelTests
{
    [Fact]
    public void Material_listing_defaults_to_active_with_zero_quantity()
    {
        var listing = new MaterialListing();

        Assert.True(listing.IsActive);
        Assert.Equal(0, listing.AvailableQuantity);
        Assert.Empty(listing.RowVersion);
    }

    [Fact]
    public void Material_order_defaults_to_pending_review()
    {
        var order = new MaterialOrder();

        Assert.Equal(MaterialOrderStatus.PendingReview, order.Status);
        Assert.Empty(order.Lines);
    }

    [Fact]
    public void Manufacturing_request_defaults_to_pending_approval()
    {
        var request = new ManufacturingRequest();

        Assert.Equal(ManufacturingRequestStatus.PendingApproval, request.Status);
        Assert.Empty(request.Offers);
    }

    [Fact]
    public void Workflow_statuses_are_distinct_and_have_expected_values()
    {
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, Enum.GetValues<MaterialOrderStatus>().Select(x => (int)x));
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Enum.GetValues<ManufacturingRequestStatus>().Select(x => (int)x));
        Assert.Equal(new[] { 1, 2, 3, 4 }, Enum.GetValues<VerificationStatus>().Select(x => (int)x));
    }

    [Fact]
    public void Db_context_configures_money_precision_foreign_keys_and_nonnegative_stock_constraint()
    {
        using var db = CreateContext();
        var model = db.GetService<IDesignTimeModel>().Model;
        var listing = model.FindEntityType(typeof(MaterialListing))!;
        var price = listing.FindProperty(nameof(MaterialListing.UnitPrice))!;
        var stockConstraint = listing.GetCheckConstraints().Single();

        Assert.Equal("decimal(18,2)", price.GetColumnType());
        Assert.Equal("[AvailableQuantity] >= 0", stockConstraint.Sql);
        Assert.Contains(listing.GetForeignKeys(), fk => fk.DeleteBehavior == DeleteBehavior.Restrict);
        Assert.True(listing.FindProperty(nameof(MaterialListing.RowVersion))!.IsConcurrencyToken);
        Assert.Equal("decimal(18,2)", model.FindEntityType(typeof(MaterialOrder))!
            .FindProperty(nameof(MaterialOrder.TotalAmount))!.GetColumnType());
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SilaModelInspection;Trusted_Connection=True;")
            .Options;
        return new ApplicationDbContext(options);
    }
}
