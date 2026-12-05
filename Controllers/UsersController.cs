using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class UsersController : Controller
{
    private readonly IInventoryMockService _mock;
    public UsersController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search, int page = 1)
    {
        var users = _mock.GetUsers();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            users.Users = users.Users.Where(user =>
                user.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                user.UserName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                user.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                user.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                user.Department.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                user.Roles.Any(role => role.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
        }

        var paged = PaginationHelper.GetPage(users.Users, page);
        users.Users = paged.Items;
        users.Pagination = paged.Pagination;
        return View(users);
    }
    public IActionResult Create() => View("Form", _mock.GetUsers());
    public IActionResult Edit(int id) => View("Form", _mock.GetUsers());
    public IActionResult Details(int id) => View(_mock.GetUser(id) ?? _mock.GetUsers().Users.First());
}
