using Bussinessamnibus.WebApp.Client.Pages;
using Bussinessamnibus.WebApp.Components;
using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Hubs;
using Bussinessamnibus.WebApp.Modules;
using Bussinessamnibus.WebApp.Modules.Accounting;
using Bussinessamnibus.WebApp.Modules.Erp;
using Bussinessamnibus.WebApp.Modules.Metrc;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/root/.aspnet/DataProtection-Keys"));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IGeneralLedgerService, GeneralLedgerService>();
builder.Services.AddScoped<IAccountsPayableService, AccountsPayableService>();
builder.Services.AddScoped<IAccountsReceivableService, AccountsReceivableService>();
builder.Services.AddScoped<IBankingService, BankingService>();
builder.Services.AddScoped<ITaxationService, TaxationService>();
builder.Services.AddScoped<IBudgetingService, BudgetingService>();
builder.Services.AddScoped<IPayrollService, PayrollService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<InventoryService>();

// Metrc Integration Services
builder.Services.AddHttpClient<MetrcApiClient>(client =>
{
    var metrcConfig = builder.Configuration.GetSection("Metrc");
    client.BaseAddress = new Uri(metrcConfig["ApiUrl"]);
});
builder.Services.AddScoped<MetrcIntegrationService>();
builder.Services.AddHostedService<MetrcReportingService>();

builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Bussinessamnibus.WebApp.Client._Imports).Assembly);

app.MapHub<NotificationHub>("/notificationHub");
app.MapHub<ChatHub>("/chatHub");

app.Run();
