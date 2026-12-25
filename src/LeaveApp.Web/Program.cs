using LeaveApp.Application;
using LeaveApp.Application.Abstractions;
using LeaveApp.Infrastructure;
using LeaveApp.Infrastructure.Persistence;
using LeaveApp.Web.Components;
using LeaveApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddApplication();
builder.Services.AddSingleton(TimeProvider.System);   // "now", injectable so it can be faked
builder.Services.AddInfrastructure(builder.Configuration);

// The picked user, one per circuit (browser tab); handlers only see the ICurrentUser interface
builder.Services.AddScoped<CurrentUserState>();
builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUserState>());

var app = builder.Build();

// Create the SQLite database and the test users on first run
await SeedData.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
