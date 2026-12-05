using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class DeliveryOrdersController : Controller
{
    private readonly IInventoryMockService _mock;
    public DeliveryOrdersController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search) => View(_mock.GetDeliveryOrders(search));
    public IActionResult Create() => View("Form", _mock.GetEmptyDeliveryOrder());
    public IActionResult Edit(int id) => View("Form", _mock.GetDeliveryOrder(id) ?? _mock.GetEmptyDeliveryOrder());
    public IActionResult Details(int id) => View(_mock.GetDeliveryOrder(id) ?? _mock.GetDeliveryOrders().Orders.First());
}
