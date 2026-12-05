using IMSystem.Services.Contracts;
using IMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class SettingsController : Controller
{
    private readonly IInventoryMockService _mock;
    public SettingsController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index() => View(_mock.GetSettingsCards());
    public IActionResult Lookup(string type, string? search, string? status)
    {
        bool? active = status == "active" ? true : status == "inactive" ? false : null;
        return View(_mock.GetLookupPage(type, search, active));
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
