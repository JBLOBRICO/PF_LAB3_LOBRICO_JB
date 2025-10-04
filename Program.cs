using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PF_LAB3.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configure ApplicationDbContext (Identity)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Configure Identity (modern .NET 8 style)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Change to true if you want confirmed accounts
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 🔹 Configure GreedDbContext (for Card data)
builder.Services.AddDbContext<GreedDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GreedConnection")));

// 🔹 Add MVC Controllers and Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 🔹 Build app
var app = builder.Build();

// 🔹 Configure HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 🔹 Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cards}/{action=Index}/{id?}");

// 🔹 Razor Pages (for Identity UI)
app.MapRazorPages();

app.Run();
