using IMSystem.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class ReportsController : Controller
{
    private readonly IInventoryMockService _mock;
    public ReportsController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetReports());
}
