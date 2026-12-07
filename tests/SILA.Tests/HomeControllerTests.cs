using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SILA.Web.Controllers;
using SILA.Web.Models;
using SILA.Web.Models.Entities;
using SILA.Web.Services.Interfaces;

namespace SILA.Tests;

public class HomeControllerTests
{
    [Fact]
    public void Index_returns_index_view()
    {
        var result = CreateController().Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Null(view.ViewName);
    }

    [Fact]
    public void Privacy_returns_privacy_view()
    {
        var result = CreateController().Privacy();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Null(view.ViewName);
    }

    [Fact]
    public void Error_returns_model_with_request_identifier()
    {
        var controller = CreateController();
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        controller.HttpContext.TraceIdentifier = "request-123";

        var result = Assert.IsType<ViewResult>(controller.Error());
        var model = Assert.IsType<ErrorViewModel>(result.Model);

        Assert.Equal("request-123", model.RequestId);
    }

    [Fact]
    public void Error_response_is_not_cached()
    {
        var method = typeof(HomeController).GetMethod(nameof(HomeController.Error))!;

        var attribute = Assert.Single(method.GetCustomAttributes(typeof(ResponseCacheAttribute), false));
        var cache = Assert.IsType<ResponseCacheAttribute>(attribute);

        Assert.Equal(0, cache.Duration);
        Assert.Equal(ResponseCacheLocation.None, cache.Location);
        Assert.True(cache.NoStore);
    }

    private static HomeController CreateController() =>
        new(new StubOrganizationService(), NullLogger<HomeController>.Instance);

    private sealed class StubOrganizationService : IOrganizationService
    {
        public Task<Organization?> GetByIdAsync(int id) => Task.FromResult<Organization?>(null);
        public Task<Organization?> GetByUserIdAsync(string userId) => Task.FromResult<Organization?>(null);
        public Task<bool> UpdateProfileAsync(Organization organization) => Task.FromResult(true);
        public Task<(IEnumerable<Organization> Items, int TotalCount)> GetFactoriesAsync(string? search = null, string? city = null, int page = 1, int pageSize = 10) =>
            Task.FromResult((Enumerable.Empty<Organization>(), 0));
        public Task<(IEnumerable<Organization> Items, int TotalCount)> GetSuppliersAsync(string? search = null, string? city = null, int page = 1, int pageSize = 10) =>
            Task.FromResult((Enumerable.Empty<Organization>(), 0));
        public Task<bool> IsVerifiedAsync(int organizationId) => Task.FromResult(true);
    }
}
