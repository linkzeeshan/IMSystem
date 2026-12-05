using IMSystem.Web.Services.Contracts;
using IMSystem.Web.Services.Mock;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddSingleton<IInventoryMockService, InventoryMockService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "settingsLookup",
    pattern: "Settings/{type:regex(^(companies|agents|banks|booking-statuses|shipping-lines|countries|parties|items|godowns|buyers|brokers|packing-types)$)}",
    defaults: new { controller = "Settings", action = "Lookup" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
