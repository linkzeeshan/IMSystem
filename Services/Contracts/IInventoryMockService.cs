using IMSystem.Web.ViewModels;

namespace IMSystem.Web.Services.Contracts;

public interface IInventoryMockService
{
    DashboardViewModel GetDashboard();
    BookingListViewModel GetBookingList(string? status = null, string? search = null);
    BookingVm? GetBooking(int id);
    BookingFormViewModel GetBookingForm(int? id = null);
    void SaveBooking(BookingVm booking);

    StockListViewModel GetStockList(string? search = null);
    StockLotVm? GetStockLot(int id);
    StockLotVm GetEmptyStockLot();

    DeliveryOrderListViewModel GetDeliveryOrders(string? search = null);
    DeliveryOrderVm? GetDeliveryOrder(int id);
    DeliveryOrderVm GetEmptyDeliveryOrder();

    InvoiceListViewModel GetInvoices(string? search = null);
    InvoiceVm? GetInvoice(int id);
    InvoiceVm GetEmptyInvoice();

    UserManagementViewModel GetUsers();
    UserVm? GetUser(int id);
    RoleVm? GetRole(int id);
    IReadOnlyList<RoleVm> GetRoles();

    IReadOnlyList<SettingsLandingCardVm> GetSettingsCards();
    LookupPageVm GetLookupPage(string type, string? search = null, bool? isActive = null);
    void UpsertLookup(string type, LookupItemVm item);
    void ToggleLookup(string type, int id);
    void DeleteLookup(string type, int id);

    IReadOnlyList<ReportCardVm> GetReports();
}
