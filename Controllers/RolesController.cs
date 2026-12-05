using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class RolesController : Controller
{
    private readonly IInventoryMockService _mock;
    public RolesController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetRoles());
}
