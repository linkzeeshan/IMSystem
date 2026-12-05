namespace IMSystem.Web.ViewModels;

public sealed class PageActionVm
{
    public string Label { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Url { get; set; } = "#";
    public string Style { get; set; } = "secondary";
}

public sealed class ActivityVm
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Actor { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Tone { get; set; } = "info";
}

public sealed class LookupItemVm
{
    public int Id { get; set; }
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Extra1 { get; set; }
    public string? Extra2 { get; set; }
    public int SortOrder { get; set; }
    public string Color { get; set; } = "slate";
    public bool IsTerminal { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedOn { get; set; } = DateTime.Today;
}

public sealed class LookupPageVm
{
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string SingularTitle { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public IReadOnlyList<LookupItemVm> Items { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<string> Fields { get; set; } = Array.Empty<string>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class SettingsLandingCardVm
{
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public int Count { get; set; }
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
}

public sealed class DashboardKpiVm
{
    public string Title { get; set; } = "";
    public string Value { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Tone { get; set; } = "slate";
    public string Url { get; set; } = "#";
}

public sealed class DashboardViewModel
{
    public IReadOnlyList<DashboardKpiVm> Kpis { get; set; } = Array.Empty<DashboardKpiVm>();
    public IReadOnlyList<StatusCountVm> BookingStatuses { get; set; } = Array.Empty<StatusCountVm>();
    public IReadOnlyList<StatusCountVm> StockByGodown { get; set; } = Array.Empty<StatusCountVm>();
    public IReadOnlyList<InvoiceVm> RecentInvoices { get; set; } = Array.Empty<InvoiceVm>();
    public IReadOnlyList<DeliveryOrderVm> ExpiringDeliveryOrders { get; set; } = Array.Empty<DeliveryOrderVm>();
    public IReadOnlyList<ActivityVm> Activities { get; set; } = Array.Empty<ActivityVm>();
}

public sealed class StatusCountVm
{
    public string Label { get; set; } = "";
    public int Count { get; set; }
    public string Tone { get; set; } = "slate";
}

public sealed class BookingVm
{
    public int Id { get; set; }
    public string BookingNo { get; set; } = "";
    public string Company { get; set; } = "";
    public string ShippingLine { get; set; } = "";
    public string BlNumber { get; set; } = "";
    public string InvoiceNumber { get; set; } = "";
    public DateTime BookingDate { get; set; }
    public DateTime ShipmentDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string Country { get; set; } = "";
    public string Party { get; set; } = "";
    public string BookingFor { get; set; } = "";
    public string ContainerNumber { get; set; } = "";
    public string Agent { get; set; } = "";
    public int NumberOfContainers { get; set; }
    public decimal Weight { get; set; }
    public decimal Price { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Commission { get; set; }
    public decimal DocWeight { get; set; }
    public decimal DocPerTonAmount { get; set; }
    public decimal DocTotalAmount { get; set; }
    public decimal AdvanceAmount { get; set; }
    public decimal AdvancePaid { get; set; }
    public decimal RemainingAdvance { get; set; }
    public string Bank { get; set; } = "";
    public int DetentionFreeDays { get; set; }
    public DateTime FreeTimeTo { get; set; }
    public string Status { get; set; } = "";
    public string StatusTone { get; set; } = "slate";
    public bool CanCreateStock => Status == "Gate Out Cleared";
    public IReadOnlyList<ActivityVm> Activity { get; set; } = Array.Empty<ActivityVm>();
}

public sealed class BookingListViewModel
{
    public IReadOnlyList<BookingVm> Bookings { get; set; } = Array.Empty<BookingVm>();
    public IReadOnlyList<LookupItemVm> Companies { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Agents { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Banks { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Statuses { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Countries { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Parties { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> ShippingLines { get; set; } = Array.Empty<LookupItemVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class BookingFormViewModel
{
    public BookingVm Booking { get; set; } = new();
    public BookingListViewModel Lookups { get; set; } = new();
    public bool IsEdit { get; set; }
}

public sealed class StockLotVm
{
    public int Id { get; set; }
    public string LotNo { get; set; } = "";
    public DateTime EntryDate { get; set; }
    public string Godown { get; set; } = "";
    public string Item { get; set; } = "";
    public string ItemDescription { get; set; } = "";
    public decimal InitialBalance { get; set; }
    public decimal InitialWeight { get; set; }
    public decimal QuantitySold { get; set; }
    public decimal InHandQuantity { get; set; }
    public string Packing { get; set; } = "";
    public string PackingType { get; set; } = "";
    public decimal Rate { get; set; }
    public decimal RateCount { get; set; }
    public decimal RatePerKg { get; set; }
    public decimal TotalAmount { get; set; }
    public string Comments { get; set; } = "";
    public string Status { get; set; } = "Available";
    public IReadOnlyList<ActivityVm> Movements { get; set; } = Array.Empty<ActivityVm>();
}

public sealed class StockListViewModel
{
    public IReadOnlyList<StockLotVm> Lots { get; set; } = Array.Empty<StockLotVm>();
    public IReadOnlyList<LookupItemVm> Godowns { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Items { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> PackingTypes { get; set; } = Array.Empty<LookupItemVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class DeliveryOrderVm
{
    public int Id { get; set; }
    public string DoNumber { get; set; } = "";
    public DateTime DoDate { get; set; }
    public DateTime ValidityDate { get; set; }
    public string Buyer { get; set; } = "";
    public string Item { get; set; } = "";
    public string LotNo { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Broker { get; set; } = "";
    public string Godown { get; set; } = "";
    public string WeightOption { get; set; } = "";
    public string Status { get; set; } = "Active";
    public decimal AvailableInHand { get; set; }
    public bool IsBilled { get; set; }
    public int DaysToExpire => (ValidityDate.Date - DateTime.Today).Days;
}

public sealed class DeliveryOrderListViewModel
{
    public IReadOnlyList<DeliveryOrderVm> Orders { get; set; } = Array.Empty<DeliveryOrderVm>();
    public IReadOnlyList<LookupItemVm> Buyers { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Brokers { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Godowns { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<LookupItemVm> Items { get; set; } = Array.Empty<LookupItemVm>();
    public IReadOnlyList<StockLotVm> Lots { get; set; } = Array.Empty<StockLotVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class InvoiceVm
{
    public int Id { get; set; }
    public string InvoiceNo { get; set; } = "";
    public DateTime InvoiceDate { get; set; }
    public string Buyer { get; set; } = "";
    public IReadOnlyList<string> LinkedDos { get; set; } = Array.Empty<string>();
    public decimal Weight { get; set; }
    public decimal Tulai { get; set; }
    public decimal Plastic { get; set; }
    public decimal Bardana { get; set; }
    public decimal Cartage { get; set; }
    public decimal ItemsAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = "Unpaid";
    public string CreatedBy { get; set; } = "Admin";
}

public sealed class InvoiceListViewModel
{
    public IReadOnlyList<InvoiceVm> Invoices { get; set; } = Array.Empty<InvoiceVm>();
    public IReadOnlyList<DeliveryOrderVm> AvailableDos { get; set; } = Array.Empty<DeliveryOrderVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class UserVm
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Department { get; set; } = "";
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
    public bool IsActive { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? LastLogin { get; set; }
    public DateTime CreatedOn { get; set; }
}

public sealed class RoleVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int UserCount { get; set; }
    public bool IsSystem { get; set; }
}

public sealed class UserManagementViewModel
{
    public IReadOnlyList<UserVm> Users { get; set; } = Array.Empty<UserVm>();
    public IReadOnlyList<RoleVm> Roles { get; set; } = Array.Empty<RoleVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class RoleListViewModel
{
    public IReadOnlyList<RoleVm> Roles { get; set; } = Array.Empty<RoleVm>();
    public PaginationVm Pagination { get; set; } = new();
}

public sealed class ReportCardVm
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Accent { get; set; } = "slate";
}
public record PageHeaderVm(string Title, string Subtitle, string? PrimaryText = null, string? PrimaryUrl = null, string? SecondaryText = null, string? SecondaryUrl = null);
public record FilterBarVm(string Placeholder, string? Status = null);
public record StatusBadgeVm(string Label, string Tone);
