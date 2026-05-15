using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SibekoSystems.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE CONNECTION: 
// Swapped to SQLite because SQL Server LocalDB failed to start. 
// This creates 'SibekoSystems.db' in your project root.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString)); //

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. IDENTITY SYSTEM: 
// This handles the logins for your uncle, aunt, and any future admins.
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false; // Set to false for easier local testing
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. MIDDLEWARE PIPELINE:
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Ensures users must log in
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();