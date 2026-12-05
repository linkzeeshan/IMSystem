using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class InvoicesController : Controller
{
    private readonly IInventoryMockService _mock;
    public InvoicesController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? search, int page = 1)
    {
        var model = _mock.GetInvoices(search);
        var paged = PaginationHelper.GetPage(model.Invoices, page);
        model.Invoices = paged.Items;
        model.Pagination = paged.Pagination;
        return View(model);
    }
    public IActionResult Create() => View(_mock.GetInvoices());
    public IActionResult Details(int id) => View(_mock.GetInvoice(id) ?? _mock.GetInvoices().Invoices.First());
    public IActionResult Preview(int id) => View(_mock.GetInvoice(id) ?? _mock.GetInvoices().Invoices.First());
}
