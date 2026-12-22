using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IEmailCatalogService _catalog;

    public HomeController(IEmailCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = EmailServerController.BuildPageViewModel(
            _catalog,
            TempData["EnquirySuccess"] as bool?,
            TempData["EnquiryRef"]?.ToString(),
            TempData["EnquiryMessage"]?.ToString(),
            "/");
        return View("~/Views/EmailServer/Index.cshtml", model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Terms()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
