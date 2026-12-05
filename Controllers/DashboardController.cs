using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class DashboardController : Controller
{
    private readonly IInventoryMockService _mock;
    public DashboardController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetDashboard());
}
