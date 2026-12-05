using System.Collections.Frozen;
using IMSystem.Web.Services.Contracts;
using IMSystem.Web.ViewModels;

namespace IMSystem.Web.Services.Mock;

public sealed class InventoryMockService : IInventoryMockService
{
    private readonly List<LookupItemVm> _lookups = new();
    private readonly List<BookingVm> _bookings = new();
    private readonly List<StockLotVm> _stock = new();
    private readonly List<DeliveryOrderVm> _orders = new();
    private readonly List<InvoiceVm> _invoices = new();
    private readonly List<UserVm> _users = new();
    private readonly List<RoleVm> _roles = new();

    private static readonly FrozenDictionary<string, (string Title, string Singular, string Icon, string Description, string[] Fields)> LookupMeta = new Dictionary<string, (string Title, string Singular, string Icon, string Description, string[] Fields)>(StringComparer.Ordinal)
    {
        ["companies"] = ("Companies", "Company", "🏢", "Companies used in booking and shipment records", new[] { "Name", "Code", "Description", "Status" }),
        ["agents"] = ("Agents", "Agent", "🧭", "Clearing and forwarding agents", new[] { "Name", "Email", "Phone", "Description", "Status" }),
        ["banks"] = ("Banks", "Bank", "🏦", "Banks used in booking finance workflow", new[] { "Name", "Code", "Extra1", "Extra2", "Description", "Status" }),
        ["booking-statuses"] = ("Booking Statuses", "Booking Status", "🚦", "Configurable booking lifecycle statuses", new[] { "Name", "Code", "SortOrder", "Color", "IsTerminal", "Status" }),
        ["shipping-lines"] = ("Shipping Lines", "Shipping Line", "🚢", "Shipping companies and lines", new[] { "Name", "Code", "Phone", "Status" }),
        ["countries"] = ("Countries", "Country", "🌍", "Country lookup for booking origin and destination", new[] { "Name", "Code", "Status" }),
        ["parties"] = ("Parties", "Party", "🤝", "Parties and customer accounts", new[] { "Name", "Extra1", "Phone", "Email", "Status" }),
        ["items"] = ("Items", "Item", "📦", "Stock and inventory items", new[] { "Name", "Code", "Extra1", "Status" }),
        ["godowns"] = ("Godowns", "Godown", "🏬", "Warehouses and storage locations", new[] { "Name", "Extra1", "Extra2", "Status" }),
        ["buyers"] = ("Buyers", "Buyer", "🛒", "Buyers used in delivery orders and invoices", new[] { "Name", "Phone", "Email", "Status" }),
        ["brokers"] = ("Brokers", "Broker", "👥", "Brokers linked with delivery orders", new[] { "Name", "Phone", "Email", "Status" }),
        ["packing-types"] = ("Packing Types", "Packing Type", "🧰", "Packing configurations for stock lots", new[] { "Name", "Code", "Status" })
    }.ToFrozenDictionary(StringComparer.Ordinal);

    public InventoryMockService()
    {
        SeedLookups();
        SeedBookings();
        SeedStock();
        SeedDeliveryOrders();
        SeedInvoices();
        SeedUsersAndRoles();
    }

    public DashboardViewModel GetDashboard()
    {
        var statuses = _bookings.GroupBy(x => x.Status).Select(g => new StatusCountVm { Label = g.Key, Count = g.Count(), Tone = ToneForStatus(g.Key) }).ToList();
        var stockByGodown = _stock.GroupBy(x => x.Godown).Select(g => new StatusCountVm { Label = g.Key, Count = Convert.ToInt32(g.Sum(x => x.InHandQuantity)), Tone = "blue" }).ToList();
        var unpaid = _invoices.Where(x => x.PaymentStatus == "Unpaid").ToList();
        return new DashboardViewModel
        {
            Kpis = new List<DashboardKpiVm>
            {
                new() { Title="Total Bookings", Value=_bookings.Count.ToString(), Subtitle="All active shipment bookings", Icon="📘", Tone="blue", Url="/Bookings" },
                new() { Title="Gate Out Cleared", Value=_bookings.Count(x=>x.Status=="Gate Out Cleared").ToString(), Subtitle="Ready for stock entry", Icon="✅", Tone="green", Url="/Bookings?status=Gate Out Cleared" },
                new() { Title="Pending Documents", Value=_bookings.Count(x=>x.Status=="Waiting for Documents").ToString(), Subtitle="Requires operations attention", Icon="📄", Tone="amber", Url="/Bookings?status=Waiting for Documents" },
                new() { Title="Stock In Hand", Value=_stock.Sum(x=>x.InHandQuantity).ToString("N0"), Subtitle="Units across godowns", Icon="🏬", Tone="purple", Url="/Stock" },
                new() { Title="Low Stock Lots", Value=_stock.Count(x=>x.InHandQuantity<100).ToString(), Subtitle="Below operating threshold", Icon="⚠️", Tone="red", Url="/Stock" },
                new() { Title="Active DOs", Value=_orders.Count(x=>x.Status=="Active").ToString(), Subtitle="Open delivery orders", Icon="🚚", Tone="cyan", Url="/DeliveryOrders" },
                new() { Title="Expiring DOs", Value=_orders.Count(x=>x.DaysToExpire <= 3 && x.DaysToExpire >= 0).ToString(), Subtitle="Within three days", Icon="⏳", Tone="amber", Url="/DeliveryOrders?status=expiring" },
                new() { Title="Unpaid Invoices", Value=unpaid.Count.ToString(), Subtitle=unpaid.Sum(x=>x.TotalAmount).ToString("C0"), Icon="💳", Tone="red", Url="/Invoices?status=unpaid" },
                new() { Title="Invoice Value", Value=_invoices.Sum(x=>x.TotalAmount).ToString("C0"), Subtitle="Current mock book", Icon="📈", Tone="green", Url="/Invoices" }
            },
            BookingStatuses = statuses,
            StockByGodown = stockByGodown,
            RecentInvoices = _invoices.OrderByDescending(x=>x.InvoiceDate).Take(5).ToList(),
            ExpiringDeliveryOrders = _orders.OrderBy(x=>x.ValidityDate).Take(5).ToList(),
            Activities = RecentActivities()
        };
    }

    public BookingListViewModel GetBookingList(string? status = null, string? search = null)
    {
        var q = _bookings.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x =>
                x.BookingNo.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Company.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Party.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.BlNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.InvoiceNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.ContainerNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Status.Contains(s, StringComparison.OrdinalIgnoreCase));
        }
        return BuildBookingListVm(q.OrderByDescending(x=>x.BookingDate).ToList());
    }

    public BookingVm? GetBooking(int id) => _bookings.FirstOrDefault(x => x.Id == id);

    public BookingFormViewModel GetBookingForm(int? id = null)
    {
        var booking = id.HasValue ? GetBooking(id.Value) ?? NewBooking() : NewBooking();
        return new BookingFormViewModel { Booking = booking, IsEdit = id.HasValue, Lookups = BuildBookingListVm(_bookings) };
    }

    public void SaveBooking(BookingVm booking)
    {
        if (booking.Id == 0)
        {
            booking.Id = _bookings.Max(x => x.Id) + 1;
            booking.BookingNo = $"BKG-{DateTime.Today:yyyy}-{booking.Id:000}";
            booking.StatusTone = ToneForStatus(booking.Status);
            booking.TotalAmount = booking.Weight * booking.Price;
            booking.RemainingAdvance = booking.AdvanceAmount - booking.AdvancePaid;
            booking.DocTotalAmount = booking.DocWeight * booking.DocPerTonAmount;
            booking.Activity = NewActivity("Created", "Booking created in mock UI", "Admin");
            _bookings.Add(booking);
        }
        else
        {
            var existing = GetBooking(booking.Id);
            if (existing == null) return;
            var idx = _bookings.IndexOf(existing);
            booking.StatusTone = ToneForStatus(booking.Status);
            booking.Activity = existing.Activity;
            _bookings[idx] = booking;
        }
    }

    public StockListViewModel GetStockList(string? search = null)
    {
        var q = _stock.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x =>
                x.LotNo.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Godown.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Item.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.ItemDescription.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Packing.Contains(s, StringComparison.OrdinalIgnoreCase));
        }
        return new StockListViewModel
        {
            Lots = q.OrderByDescending(x=>x.EntryDate).ToList(),
            Godowns = ActiveLookups("godowns"),
            Items = ActiveLookups("items"),
            PackingTypes = ActiveLookups("packing-types")
        };
    }

    public StockLotVm? GetStockLot(int id) => _stock.FirstOrDefault(x => x.Id == id);
    public StockLotVm GetEmptyStockLot() => new()
    {
        Id = 0,
        LotNo = $"LOT-{DateTime.Today:yyyyMMdd}-{_stock.Count + 1:000}",
        EntryDate = DateTime.Today,
        Godown = ActiveLookups("godowns").First().Name,
        Item = ActiveLookups("items").First().Name,
        Packing = "Bag",
        PackingType = ActiveLookups("packing-types").First().Name,
        Status = "Available"
    };

    public DeliveryOrderListViewModel GetDeliveryOrders(string? search = null)
    {
        var q = _orders.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x =>
                x.DoNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Buyer.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Item.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.LotNo.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Broker.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Godown.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Status.Contains(s, StringComparison.OrdinalIgnoreCase));
        }
        return new DeliveryOrderListViewModel
        {
            Orders = q.OrderByDescending(x=>x.DoDate).ToList(),
            Buyers = ActiveLookups("buyers"),
            Brokers = ActiveLookups("brokers"),
            Godowns = ActiveLookups("godowns"),
            Items = ActiveLookups("items"),
            Lots = _stock
        };
    }

    public DeliveryOrderVm? GetDeliveryOrder(int id) => _orders.FirstOrDefault(x => x.Id == id);
    public DeliveryOrderVm GetEmptyDeliveryOrder() => new()
    {
        Id = 0,
        DoNumber = $"DO-{DateTime.Today:yyyyMMdd}-{_orders.Count + 1:000}",
        DoDate = DateTime.Today,
        ValidityDate = DateTime.Today.AddDays(5),
        Buyer = ActiveLookups("buyers").First().Name,
        Item = ActiveLookups("items").First().Name,
        LotNo = _stock.First().LotNo,
        Godown = ActiveLookups("godowns").First().Name,
        Broker = ActiveLookups("brokers").First().Name,
        WeightOption = "Chota Kanta",
        AvailableInHand = _stock.First().InHandQuantity
    };

    public InvoiceListViewModel GetInvoices(string? search = null)
    {
        var q = _invoices.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x => x.InvoiceNo.Contains(s, StringComparison.OrdinalIgnoreCase) || x.Buyer.Contains(s, StringComparison.OrdinalIgnoreCase) || x.LinkedDos.Any(d => d.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }
        return new InvoiceListViewModel { Invoices = q.OrderByDescending(x=>x.InvoiceDate).ToList(), AvailableDos = _orders.Where(x=>!x.IsBilled).ToList() };
    }

    public InvoiceVm? GetInvoice(int id) => _invoices.FirstOrDefault(x => x.Id == id);
    public InvoiceVm GetEmptyInvoice() => new()
    {
        Id = 0,
        InvoiceNo = $"INV-{DateTime.Today:yyyyMMdd}-{_invoices.Count + 1:000}",
        InvoiceDate = DateTime.Today,
        Buyer = ActiveLookups("buyers").First().Name,
        LinkedDos = _orders.Take(2).Select(x=>x.DoNumber).ToList(),
        PaymentStatus = "Unpaid"
    };

    public UserManagementViewModel GetUsers() => new() { Users = _users, Roles = _roles };
    public UserVm? GetUser(int id) => _users.FirstOrDefault(x => x.Id == id);
    public RoleVm? GetRole(int id) => _roles.FirstOrDefault(x => x.Id == id);
    public IReadOnlyList<RoleVm> GetRoles() => _roles;

    public IReadOnlyList<SettingsLandingCardVm> GetSettingsCards()
    {
        return LookupMeta.Select(kv =>
        {
            var items = _lookups.Where(x => x.Type == kv.Key).ToList();
            return new SettingsLandingCardVm
            {
                Type = kv.Key,
                Title = kv.Value.Title,
                Description = kv.Value.Description,
                Icon = kv.Value.Icon,
                Count = items.Count,
                ActiveCount = items.Count(x=>x.IsActive),
                InactiveCount = items.Count(x=>!x.IsActive)
            };
        }).ToList();
    }

    public LookupPageVm GetLookupPage(string type, string? search = null, bool? isActive = null)
    {
        if (!LookupMeta.TryGetValue(type, out var meta))
        {
            type = "companies";
            meta = LookupMeta[type];
        }
        var q = _lookups.Where(x => x.Type == type);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || x.Code.Contains(search, StringComparison.OrdinalIgnoreCase));
        if (isActive.HasValue) q = q.Where(x => x.IsActive == isActive.Value);
        return new LookupPageVm
        {
            Type = type,
            Title = meta.Title,
            SingularTitle = meta.Singular,
            Icon = meta.Icon,
            Description = meta.Description,
            Fields = meta.Fields,
            Items = q.OrderBy(x=>x.SortOrder).ThenBy(x=>x.Name).ToList()
        };
    }

    public void UpsertLookup(string type, LookupItemVm item)
    {
        if (!LookupMeta.ContainsKey(type)) return;
        item.Type = type;
        item.UpdatedOn = DateTime.Now;
        if (item.Id == 0)
        {
            item.Id = _lookups.Count == 0 ? 1 : _lookups.Max(x=>x.Id) + 1;
            _lookups.Add(item);
        }
        else
        {
            var existing = _lookups.FirstOrDefault(x => x.Id == item.Id && x.Type == type);
            if (existing == null) return;
            var idx = _lookups.IndexOf(existing);
            _lookups[idx] = item;
        }
    }

    public void ToggleLookup(string type, int id)
    {
        var item = _lookups.FirstOrDefault(x => x.Type == type && x.Id == id);
        if (item != null) { item.IsActive = !item.IsActive; item.UpdatedOn = DateTime.Now; }
    }

    public void DeleteLookup(string type, int id)
    {
        var item = _lookups.FirstOrDefault(x => x.Type == type && x.Id == id);
        if (item != null) { item.IsActive = false; item.Description = (item.Description + " (soft deleted)").Trim(); item.UpdatedOn = DateTime.Now; }
    }

    public IReadOnlyList<ReportCardVm> GetReports() => new List<ReportCardVm>
    {
        new() { Title="Booking Report", Description="Shipment, status, document, and party wise booking report.", Icon="📘", Accent="blue" },
        new() { Title="Stock Report", Description="Current in-hand quantity by lot, godown, item, and packing.", Icon="🏬", Accent="purple" },
        new() { Title="Delivery Order Report", Description="Delivery order status, validity, buyer, broker and godown report.", Icon="🚚", Accent="cyan" },
        new() { Title="Invoice Report", Description="Paid/unpaid invoice summary, DO linkage, charges and totals.", Icon="💳", Accent="green" },
        new() { Title="Party Ledger Report", Description="Party-level transaction and outstanding mock ledger view.", Icon="🤝", Accent="amber" },
        new() { Title="Godown Stock Report", Description="Godown-wise stock utilization and low-stock monitoring.", Icon="📦", Accent="red" }
    };

    private BookingListViewModel BuildBookingListVm(IReadOnlyList<BookingVm> bookings) => new()
    {
        Bookings = bookings,
        Companies = ActiveLookups("companies"),
        Agents = ActiveLookups("agents"),
        Banks = ActiveLookups("banks"),
        Statuses = ActiveLookups("booking-statuses"),
        Countries = ActiveLookups("countries"),
        Parties = ActiveLookups("parties"),
        ShippingLines = ActiveLookups("shipping-lines")
    };

    private IReadOnlyList<LookupItemVm> ActiveLookups(string type) => _lookups.Where(x => x.Type == type && x.IsActive).OrderBy(x=>x.SortOrder).ThenBy(x=>x.Name).ToList();
    private static string ToneForStatus(string status) => status switch
    {
        "Gate Out Cleared" => "green",
        "Waiting for Documents" => "amber",
        "TT Payable" => "blue",
        "Bank In Process" => "purple",
        "Customs In Process" => "cyan",
        "Cancelled" => "red",
        _ => "slate"
    };

    private static IReadOnlyList<ActivityVm> NewActivity(string title, string description, string actor) => new List<ActivityVm>
    {
        new() { Title = title, Description = description, Actor = actor, Timestamp = DateTime.Now, Tone = "blue" }
    };

    private IReadOnlyList<ActivityVm> RecentActivities() => new List<ActivityVm>
    {
        new() { Title="Booking status updated", Description="BKG-2026-004 moved to Gate Out Cleared", Actor="Operations", Timestamp=DateTime.Now.AddMinutes(-18), Tone="green" },
        new() { Title="Delivery order created", Description="DO-20260428-006 issued against LOT-20260418-003", Actor="Warehouse", Timestamp=DateTime.Now.AddHours(-1), Tone="cyan" },
        new() { Title="Invoice marked unpaid", Description="INV-20260428-003 awaiting finance confirmation", Actor="Finance", Timestamp=DateTime.Now.AddHours(-3), Tone="amber" },
        new() { Title="Stock movement recorded", Description="45 bags deducted from North Godown", Actor="System", Timestamp=DateTime.Now.AddHours(-5), Tone="purple" }
    };

    private void SeedLookups()
    {
        int id = 1;
        void add(string type, string name, string code, string desc = "", string? email = null, string? phone = null, string? extra1 = null, string? extra2 = null, int sort = 10, string color = "slate", bool terminal = false, bool active = true)
        {
            _lookups.Add(new LookupItemVm { Id = id++, Type = type, Name = name, Code = code, Description = desc, Email = email, Phone = phone, Extra1 = extra1, Extra2 = extra2, SortOrder = sort, Color = color, IsTerminal = terminal, IsActive = active, UpdatedOn = DateTime.Today.AddDays(-sort) });
        }
        foreach (var x in new[] { "Al Noor Trading", "Pearl Commodities", "Atlas Imports", "Crescent Fibers", "Metro Textiles", "Blue Ocean Traders", "Pak Gulf Enterprises", "Horizon Logistics", "Prime Polymer Co", "Eastern Exports" }) add("companies", x, x.Split(' ')[0].ToUpperInvariant()[..Math.Min(3, x.Split(' ')[0].Length)]);
        foreach (var x in new[] { "Rapid Clear Agency", "Karachi Port Services", "Falcon Forwarders", "Ocean Gate Agents", "Swift Customs", "Noble Clearing", "PortLink Agency", "Crescent Agency" }) add("agents", x, x.Split(' ')[0].ToUpperInvariant()[..3], email:$"info@{x.Replace(" ","").ToLowerInvariant()}.com", phone:"+92 300 555 0101");
        add("banks", "HBL", "HBL", "Primary trade finance bank", extra1:"Al Noor Trading", extra2:"PK00HABB000000", sort:1);
        add("banks", "Meezan Bank", "MZN", "Islamic banking trade account", extra1:"Pearl Commodities", extra2:"PK00MEZN000001", sort:2);
        add("banks", "UBL", "UBL", "Letter of credit processing", extra1:"Atlas Imports", extra2:"PK00UNIL000002", sort:3);
        add("banks", "MCB", "MCB", "Document handling", extra1:"Crescent Fibers", extra2:"PK00MCBK000003", sort:4);
        add("banks", "Bank Alfalah", "BAF", "Trade payments", extra1:"Metro Textiles", extra2:"PK00ALFH000004", sort:5);
        add("banks", "Standard Chartered", "SCB", "Foreign transfer", extra1:"Prime Polymer", extra2:"PK00SCBL000005", sort:6);
        add("booking-statuses", "TT Payable", "TT_PAYABLE", "Telegraphic transfer pending", sort:1, color:"blue");
        add("booking-statuses", "Waiting for Documents", "WAIT_DOCS", "Documents not received", sort:2, color:"amber");
        add("booking-statuses", "Bank In Process", "BANK_PROCESS", "Bank processing documents", sort:3, color:"purple");
        add("booking-statuses", "Customs In Process", "CUSTOMS_PROCESS", "Customs clearance active", sort:4, color:"cyan");
        add("booking-statuses", "Gate Out Cleared", "GATE_OUT", "Stock can now be created", sort:5, color:"green", terminal:true);
        add("booking-statuses", "Cancelled", "CANCELLED", "Booking cancelled", sort:6, color:"red", terminal:true);
        foreach (var x in new[] { "Maersk", "MSC", "CMA CGM", "Hapag-Lloyd", "ONE Line", "Evergreen" }) add("shipping-lines", x, x.Replace(" ","").ToUpperInvariant()[..Math.Min(4,x.Replace(" ","").Length)], phone:"+92 21 111 222 333");
        foreach (var x in new[] { "China", "Thailand", "UAE", "Saudi Arabia", "Malaysia", "Vietnam", "Indonesia", "Pakistan" }) add("countries", x, x[..2].ToUpperInvariant());
        foreach (var x in new[] { "Zain Traders", "Royal Buyers", "Apex Mills", "Eastern Fabric", "Gul Ahmed Unit", "Sapphire Processing", "Nishat Supply", "Faisal Weaving" }) add("parties", x, x.Split(' ')[0].ToUpperInvariant()[..3], extra1:"Purchase Manager", email:$"orders@{x.Replace(" ","").ToLowerInvariant()}.com", phone:"+92 321 777 0101");
        foreach (var x in new[] { "Polyester Yarn", "PTA", "MEG", "Chips", "POY", "FDY", "DTY", "PSF", "Additives", "Packaging Bag" }) add("items", x, x.Replace(" ","").ToUpperInvariant()[..Math.Min(4,x.Replace(" ","").Length)], extra1:x.Contains("Yarn", StringComparison.Ordinal)?"KG":"Ton");
        add("godowns", "North Godown", "NG", "Main high volume storage", extra1:"SITE-A", extra2:"12000", sort:1);
        add("godowns", "South Godown", "SG", "Dispatch side storage", extra1:"SITE-B", extra2:"8000", sort:2);
        add("godowns", "Port Godown", "PG", "Near port temporary stock", extra1:"KPT", extra2:"5000", sort:3);
        add("godowns", "Factory Godown", "FG", "Production side storage", extra1:"Plant-1", extra2:"15000", sort:4);
        foreach (var x in new[] { "Zain Traders", "Royal Buyers", "Apex Mills", "Eastern Fabric", "Gul Ahmed Unit", "Sapphire Processing" }) add("buyers", x, x.Split(' ')[0].ToUpperInvariant()[..3], email:$"buying@{x.Replace(" ","").ToLowerInvariant()}.com", phone:"+92 321 888 0101");
        foreach (var x in new[] { "Iqbal Broker", "Saeed & Co", "Khan Associates", "Trade Bridge", "Port Bazaar", "Capital Brokers" }) add("brokers", x, x.Split(' ')[0].ToUpperInvariant()[..3], email:$"desk@{x.Replace(" ","").Replace("&","").ToLowerInvariant()}.com", phone:"+92 300 999 0101");
        foreach (var x in new[] { "Bag", "CTN", "Pallet", "Bundle", "Roll" }) add("packing-types", x, x.ToUpperInvariant(), sort:Array.IndexOf(new[] {"Bag","CTN","Pallet","Bundle","Roll"}, x)+1);
    }

    private BookingVm NewBooking() => new()
    {
        BookingNo = $"BKG-{DateTime.Today:yyyy}-{_bookings.Count + 1:000}",
        BookingDate = DateTime.Today,
        ShipmentDate = DateTime.Today.AddDays(7),
        ArrivalDate = DateTime.Today.AddDays(20),
        FreeTimeTo = DateTime.Today.AddDays(28),
        Company = ActiveLookups("companies").First().Name,
        ShippingLine = ActiveLookups("shipping-lines").First().Name,
        Country = ActiveLookups("countries").First().Name,
        Party = ActiveLookups("parties").First().Name,
        Agent = ActiveLookups("agents").First().Name,
        Bank = ActiveLookups("banks").First().Name,
        DetentionFreeDays = 14,
        Status = "TT Payable",
        StatusTone = "blue"
    };

    private void SeedBookings()
    {
        var statuses = ActiveLookups("booking-statuses").Select(x=>x.Name).ToArray();
        var companies = ActiveLookups("companies").Select(x=>x.Name).ToArray();
        var lines = ActiveLookups("shipping-lines").Select(x=>x.Name).ToArray();
        var countries = ActiveLookups("countries").Select(x=>x.Name).ToArray();
        var parties = ActiveLookups("parties").Select(x=>x.Name).ToArray();
        var agents = ActiveLookups("agents").Select(x=>x.Name).ToArray();
        var banks = ActiveLookups("banks").Select(x=>x.Name).ToArray();
        for (int i = 1; i <= 12; i++)
        {
            var status = statuses[(i-1) % statuses.Length];
            var weight = 18 + i * 2;
            var price = 1020 + i * 45;
            _bookings.Add(new BookingVm
            {
                Id = i,
                BookingNo = $"BKG-2026-{i:000}",
                Company = companies[(i-1)%companies.Length],
                ShippingLine = lines[(i-1)%lines.Length],
                BlNumber = $"BLKHI26{i:0000}",
                InvoiceNumber = $"SUP-INV-{4200+i}",
                BookingDate = DateTime.Today.AddDays(-20 + i),
                ShipmentDate = DateTime.Today.AddDays(-12 + i),
                ArrivalDate = DateTime.Today.AddDays(-2 + i*2),
                Country = countries[(i-1)%countries.Length],
                Party = parties[(i-1)%parties.Length],
                BookingFor = i%2==0 ? "Direct import" : "Trading sale",
                ContainerNumber = $"MSCU{i:000000}7",
                Agent = agents[(i-1)%agents.Length],
                NumberOfContainers = i%3 + 1,
                Weight = weight,
                Price = price,
                TotalAmount = weight * price,
                Commission = 150 + i * 12,
                DocWeight = weight - 1,
                DocPerTonAmount = 55 + i,
                DocTotalAmount = (weight-1) * (55+i),
                AdvanceAmount = 5000 + i * 320,
                AdvancePaid = 2500 + i * 200,
                RemainingAdvance = (5000 + i * 320) - (2500 + i * 200),
                Bank = banks[(i-1)%banks.Length],
                DetentionFreeDays = new[] {7,14,21,28}[(i-1)%4],
                FreeTimeTo = DateTime.Today.AddDays(8 + i),
                Status = status,
                StatusTone = ToneForStatus(status),
                Activity = new List<ActivityVm>
                {
                    new() { Title="Booking created", Description="Booking captured from shipping documents", Actor="Operations", Timestamp=DateTime.Today.AddDays(-20+i), Tone="blue" },
                    new() { Title="Status updated", Description=$"Moved to {status}", Actor="Admin", Timestamp=DateTime.Today.AddDays(-10+i), Tone=ToneForStatus(status) }
                }
            });
        }
    }

    private void SeedStock()
    {
        var godowns = ActiveLookups("godowns").Select(x=>x.Name).ToArray();
        var items = ActiveLookups("items").Select(x=>x.Name).ToArray();
        var pack = ActiveLookups("packing-types").Select(x=>x.Name).ToArray();
        for (int i=1; i<=10; i++)
        {
            var initial = 300 + i*45;
            var sold = i*24;
            _stock.Add(new StockLotVm
            {
                Id=i,
                LotNo=$"LOT-202604{i:00}-{100+i}",
                EntryDate=DateTime.Today.AddDays(-18+i),
                Godown=godowns[(i-1)%godowns.Length],
                Item=items[(i+3)%items.Length],
                ItemDescription=$"Premium grade {items[(i+3)%items.Length]} batch {i}",
                InitialBalance=initial,
                InitialWeight=initial*25,
                QuantitySold=sold,
                InHandQuantity=initial-sold,
                Packing=i%2==0?"CTN":"Bag",
                PackingType=pack[(i-1)%pack.Length],
                Rate=75+i*3,
                RateCount=initial,
                RatePerKg=2.5m+i/10m,
                TotalAmount=(initial-sold)*(75+i*3),
                Comments=i%3==0?"Low threshold watch":"Normal movement",
                Status=initial-sold<120?"Low Stock":"Available",
                Movements=new List<ActivityVm>
                {
                    new() { Title="Stock received", Description=$"{initial:N0} units entered in {godowns[(i-1)%godowns.Length]}", Actor="Warehouse", Timestamp=DateTime.Today.AddDays(-18+i), Tone="green" },
                    new() { Title="DO deduction", Description=$"{sold:N0} units issued against delivery orders", Actor="System", Timestamp=DateTime.Today.AddDays(-5+i), Tone="cyan" }
                }
            });
        }
    }

    private void SeedDeliveryOrders()
    {
        var buyers = ActiveLookups("buyers").Select(x=>x.Name).ToArray();
        var brokers = ActiveLookups("brokers").Select(x=>x.Name).ToArray();
        for (int i=1; i<=10; i++)
        {
            var lot = _stock[(i-1)%_stock.Count];
            _orders.Add(new DeliveryOrderVm
            {
                Id=i,
                DoNumber=$"DO-202604{i:00}-{200+i}",
                DoDate=DateTime.Today.AddDays(-8+i),
                ValidityDate=DateTime.Today.AddDays(i%6-1),
                Buyer=buyers[(i-1)%buyers.Length],
                Item=lot.Item,
                LotNo=lot.LotNo,
                Quantity=20+i*5,
                Broker=brokers[(i-1)%brokers.Length],
                Godown=lot.Godown,
                WeightOption=new[] {"Chota Kanta", "Bara Kanta", "Blank"}[(i-1)%3],
                Status=i%7==0?"Cancelled":(DateTime.Today.AddDays(i%6-1)<DateTime.Today?"Expired":"Active"),
                AvailableInHand=lot.InHandQuantity,
                IsBilled=i<=6
            });
        }
    }

    private void SeedInvoices()
    {
        for (int i=1; i<=8; i++)
        {
            var order = _orders[(i-1)%_orders.Count];
            var itemsAmount = order.Quantity * 85;
            var charges = 300 + i*45;
            _invoices.Add(new InvoiceVm
            {
                Id=i,
                InvoiceNo=$"INV-202604{i:00}-{500+i}",
                InvoiceDate=DateTime.Today.AddDays(-8+i),
                Buyer=order.Buyer,
                LinkedDos=new[] { order.DoNumber, _orders[(i)%_orders.Count].DoNumber },
                Weight=order.Quantity*25,
                Tulai=45+i*2,
                Plastic=60+i*3,
                Bardana=75+i*4,
                Cartage=120+i*10,
                ItemsAmount=itemsAmount,
                TotalAmount=itemsAmount+charges,
                PaymentStatus=i%3==0?"Paid":"Unpaid",
                CreatedBy=i%2==0?"Finance Manager":"Admin"
            });
        }
    }

    private void SeedUsersAndRoles()
    {
        _roles.AddRange(new[]
        {
            new RoleVm { Id=1, Name="Admin", Description="Full system access", UserCount=2, IsSystem=true },
            new RoleVm { Id=2, Name="Operations", Description="Booking and delivery operations", UserCount=3, IsSystem=true },
            new RoleVm { Id=3, Name="Finance", Description="Billing and invoice management", UserCount=2, IsSystem=true },
            new RoleVm { Id=4, Name="Warehouse", Description="Stock and godown controls", UserCount=2, IsSystem=true },
            new RoleVm { Id=5, Name="Viewer", Description="Read-only access", UserCount=4, IsSystem=false }
        });
        _users.AddRange(new[]
        {
            new UserVm { Id=1, FullName="System Administrator", UserName="admin", Email="admin@inventory.local", Phone="+92 300 111 0001", Department="IT", Roles=new[]{"Admin"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddMinutes(-12), CreatedOn=DateTime.Today.AddYears(-1) },
            new UserVm { Id=2, FullName="Ayesha Khan", UserName="ayesha.ops", Email="ayesha@inventory.local", Phone="+92 300 111 0002", Department="Operations", Roles=new[]{"Operations","Viewer"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddHours(-2), CreatedOn=DateTime.Today.AddMonths(-8) },
            new UserVm { Id=3, FullName="Bilal Ahmed", UserName="bilal.finance", Email="bilal@inventory.local", Phone="+92 300 111 0003", Department="Finance", Roles=new[]{"Finance"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddDays(-1), CreatedOn=DateTime.Today.AddMonths(-6) },
            new UserVm { Id=4, FullName="Sara Malik", UserName="sara.wh", Email="sara@inventory.local", Phone="+92 300 111 0004", Department="Warehouse", Roles=new[]{"Warehouse"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddHours(-5), CreatedOn=DateTime.Today.AddMonths(-5) },
            new UserVm { Id=5, FullName="Omar Farooq", UserName="omar.sales", Email="omar@inventory.local", Phone="+92 300 111 0005", Department="Sales", Roles=new[]{"Viewer"}, IsActive=false, IsLocked=false, LastLogin=null, CreatedOn=DateTime.Today.AddMonths(-3) },
            new UserVm { Id=6, FullName="Nida Javed", UserName="nida.admin", Email="nida@inventory.local", Phone="+92 300 111 0006", Department="IT", Roles=new[]{"Admin","Finance"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddDays(-2), CreatedOn=DateTime.Today.AddMonths(-2) },
            new UserVm { Id=7, FullName="Kamran Ali", UserName="kamran.ops", Email="kamran@inventory.local", Phone="+92 300 111 0007", Department="Operations", Roles=new[]{"Operations"}, IsActive=true, IsLocked=true, LastLogin=DateTime.Now.AddDays(-12), CreatedOn=DateTime.Today.AddMonths(-2) },
            new UserVm { Id=8, FullName="Hina Rauf", UserName="hina.viewer", Email="hina@inventory.local", Phone="+92 300 111 0008", Department="Audit", Roles=new[]{"Viewer"}, IsActive=true, IsLocked=false, LastLogin=DateTime.Now.AddDays(-3), CreatedOn=DateTime.Today.AddMonths(-1) }
        });
    }
}
