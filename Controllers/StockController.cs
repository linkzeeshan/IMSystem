using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class StockController : Controller
{
    private readonly IInventoryMockService _mock;
    public StockController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search, int page = 1)
    {
        var model = _mock.GetStockList(search);
        var paged = PaginationHelper.GetPage(model.Lots, page);
        model.Lots = paged.Items;
        model.Pagination = paged.Pagination;
        return View(model);
    }
    public IActionResult Create() => View("Form", _mock.GetEmptyStockLot());
    public IActionResult Edit(int id) => View("Form", _mock.GetStockLot(id) ?? _mock.GetEmptyStockLot());
    public IActionResult Details(int id) => View(_mock.GetStockLot(id) ?? _mock.GetStockList().Lots.First());
}
