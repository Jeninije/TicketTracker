
using Microsoft.EntityFrameworkCore;
using SupportTicketTracker.Data;
using SupportTicketTracker.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// MVC and API
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Blazor Server
builder.Services.AddServerSideBlazor();

// Ticket service
builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();

// Database initialization
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await context.Database.EnsureCreatedAsync();
    await DbInitializer.SeedAsync(context);
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Blazor
app.MapBlazorHub();

// API
app.MapControllers();

// MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tickets}/{action=Index}/{id?}");

app.Run();
