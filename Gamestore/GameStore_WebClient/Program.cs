using DataAccess.DAOs;
using GameStore_WebClient.Middleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using BussinessLogic.Interfaces;
using BussinessLogic.Service;
using BussinessLogic.Services;
using DataAccess.DAOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Models.Models;
using Repository.Interfaces;
using Repository.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<GameDAO>();
builder.Services.AddScoped<ProfileDAO>();
builder.Services.AddScoped<OrderDAO>();
builder.Services.AddScoped<OrderDetailDAO>();
builder.Services.AddScoped<MoneyManagementDAO>();
builder.Services.AddScoped<FeedbackDAO>();
builder.Services.AddScoped<CategoryDAO>();

builder.Services.AddScoped<AdminGameManagementDAO>();
builder.Services.AddScoped<AdminGameWaitListDAO>();
builder.Services.AddScoped<AdminProfileManegementDAO>();
builder.Services.AddScoped<AdminProfileWaitListDAO>();

builder.Services.AddScoped<AddMoneyDAO>();
builder.Services.AddScoped<ProfileDAO>();
builder.Services.AddScoped<FeedbackDAO>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IAddMoneyRepository, AddMoneyRepository>();

//Khai Báo Repository
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IMoneyManagementRepository, MoneyManagementRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

//Khai Báo Service
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IOrderSevice, OrderSevice>();
builder.Services.AddScoped<IOrderDetailSevice, OrderDetailSevice>();
builder.Services.AddScoped<IMoneyManagementService, MoneyManagementService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Add scopes
builder.Services.AddScoped<SellerDAO>();
builder.Services.AddScoped<RateDAO>();
builder.Services.AddScoped<WishlistDAO>();

// Add repositories
builder.Services.AddScoped<ISellerRepository, SellerRepository>();
builder.Services.AddScoped<IRateRepository, RateRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();

// Add services
builder.Services.AddScoped<ISellerService, SellerService>();
builder.Services.AddScoped<IRateService, RateService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();

builder.Services.AddScoped<AuthenticationDAO>();
builder.Services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();


builder.Services.AddRazorPages();
builder.Services.AddSignalR();
builder.Services.AddSession();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.ClaimActions.MapJsonKey("urn:google:picture", "picture", "url");
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Thời gian hết hạn mặc định
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.AddAuthorization();
// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStaticFiles();
app.UseMiddleware<CookieCheckMiddleware>();


/*app.UseMiddleware<CookieCheckMiddleware>();
*/
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseAuthentication();





app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", (context) =>
{
    context.Response.Redirect("/Home/Index");
    return Task.CompletedTask;
});

/*app.MapHub<SignalrHub>("/signalrHub");
*/
app.Run();

