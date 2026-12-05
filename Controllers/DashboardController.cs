using IMSystem.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class DashboardController : Controller
{
    private readonly IInventoryMockService _mock;
    public DashboardController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetDashboard());
}
