using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMSystem.Web.Controllers;

public sealed class BookingsController : Controller
{
    private readonly IInventoryMockService _mock;
    public BookingsController(IInventoryMockService mock) => _mock = mock;
    public IActionResult Index(string? status, string? search, int page = 1)
    {
        var model = _mock.GetBookingList(status, search);
        var paged = PaginationHelper.GetPage(model.Bookings, page);
        model.Bookings = paged.Items;
        model.Pagination = paged.Pagination;
        return View(model);
    }
    public IActionResult Create() => View("Form", _mock.GetBookingForm());
    public IActionResult Edit(int id) => View("Form", _mock.GetBookingForm(id));
    public IActionResult Details(int id) => View(_mock.GetBooking(id) ?? _mock.GetBookingList().Bookings.First());
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(BookingVm booking)
    {
        _mock.SaveBooking(booking);
        TempData["Toast"] = "Booking saved successfully.";
        return RedirectToAction(nameof(Index));
    }
}
