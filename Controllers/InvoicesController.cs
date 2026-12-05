using IMSystem.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Controllers;

public sealed class InvoicesController : Controller
{
    private readonly IInventoryMockService _mock;
    public InvoicesController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search) => View(_mock.GetInvoices(search));
    public IActionResult Create() => View(_mock.GetInvoices());
    public IActionResult Details(int id) => View(_mock.GetInvoice(id) ?? _mock.GetInvoices().Invoices.First());
    public IActionResult Preview(int id) => View(_mock.GetInvoice(id) ?? _mock.GetInvoices().Invoices.First());
}
