using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class RolesController : Controller
{
    private readonly IInventoryMockService _mock;
    public RolesController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(int page = 1)
    {
        var paged = PaginationHelper.GetPage(_mock.GetRoles(), page);
        return View(new RoleListViewModel { Roles = paged.Items, Pagination = paged.Pagination });
    }
}
