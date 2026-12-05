using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View();
}
