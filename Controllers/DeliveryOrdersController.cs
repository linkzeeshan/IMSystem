using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class DeliveryOrdersController : Controller
{
    private readonly IInventoryMockService _mock;
    public DeliveryOrdersController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search, int page = 1)
    {
        var model = _mock.GetDeliveryOrders(search);
        var paged = PaginationHelper.GetPage(model.Orders, page);
        model.Orders = paged.Items;
        model.Pagination = paged.Pagination;
        return View(model);
    }
    public IActionResult Create() => View("Form", _mock.GetEmptyDeliveryOrder());
    public IActionResult Edit(int id) => View("Form", _mock.GetDeliveryOrder(id) ?? _mock.GetEmptyDeliveryOrder());
    public IActionResult Details(int id) => View(_mock.GetDeliveryOrder(id) ?? _mock.GetDeliveryOrders().Orders.First());
}
