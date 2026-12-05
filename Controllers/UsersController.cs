using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class UsersController : Controller
{
    private readonly IInventoryMockService _mock;
    public UsersController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetUsers());
    public IActionResult Create() => View("Form", _mock.GetUsers());
    public IActionResult Edit(int id) => View("Form", _mock.GetUsers());
    public IActionResult Details(int id) => View(_mock.GetUser(id) ?? _mock.GetUsers().Users.First());
}
