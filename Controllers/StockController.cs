using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class StockController : Controller
{
    private readonly IInventoryMockService _mock;
    public StockController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search) => View(_mock.GetStockList(search));
    public IActionResult Create() => View("Form", _mock.GetEmptyStockLot());
    public IActionResult Edit(int id) => View("Form", _mock.GetStockLot(id) ?? _mock.GetEmptyStockLot());
    public IActionResult Details(int id) => View(_mock.GetStockLot(id) ?? _mock.GetStockList().Lots.First());
}
