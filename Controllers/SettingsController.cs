using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class SettingsController : Controller
{
    private readonly IInventoryMockService _mock;
    public SettingsController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetSettingsCards());
    public IActionResult Lookup(string type, string? search, string? status, int page = 1)
    {
        bool? active = status == "active" ? true : status == "inactive" ? false : null;
        var model = _mock.GetLookupPage(type, search, active);
        var paged = PaginationHelper.GetPage(model.Items, page);
        model.Items = paged.Items;
        model.Pagination = paged.Pagination;
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upsert(string type, LookupItemVm item)
    {
        _mock.UpsertLookup(type, item);
        TempData["Toast"] = $"{item.Name} saved.";
        return RedirectToAction(nameof(Lookup), new { type });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Toggle(string type, int id)
    {
        _mock.ToggleLookup(type, id);
        TempData["Toast"] = "Status updated.";
        return RedirectToAction(nameof(Lookup), new { type });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string type, int id)
    {
        _mock.DeleteLookup(type, id);
        TempData["Toast"] = "Record deactivated.";
        return RedirectToAction(nameof(Lookup), new { type });
    }
}
