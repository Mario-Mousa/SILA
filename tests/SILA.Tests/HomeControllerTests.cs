using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Controllers;
using SILA.Web.Models;

namespace SILA.Tests;

public class HomeControllerTests
{
    [Fact]
    public void Index_returns_index_view()
    {
        var result = new HomeController().Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Null(view.ViewName);
    }

    [Fact]
    public void Privacy_returns_privacy_view()
    {
        var result = new HomeController().Privacy();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Null(view.ViewName);
    }

    [Fact]
    public void Error_returns_model_with_request_identifier()
    {
        var controller = new HomeController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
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
}
