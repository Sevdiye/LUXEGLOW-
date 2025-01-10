using Microsoft.AspNetCore.Authentication.Cookies;
using Manager;
using DataAcceessLayer;
using Manager.EmailStrategy;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<OrderManager>();
builder.Services.AddScoped<CategoryManager>();
builder.Services.AddScoped<AlgorithmManager>();
builder.Services.AddScoped<ReviewManager>();

builder.Services.AddScoped<IUserDAO, UserDAO>();
builder.Services.AddScoped<IProductDAO, ProductDAO>();
builder.Services.AddScoped<IOrderDAO, OrderDAO>();
builder.Services.AddScoped<ICategoryDAO, CategoryDAO>();
builder.Services.AddScoped<IReviewDAO, ReviewDAO>();

builder.Services.AddScoped<IEmailStrategy, RegistrationEmailStrategy>();
builder.Services.AddScoped<IEmailStrategy, OrderConfirmationStrategy>();

builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new PathString("/Login"); 
        options.LogoutPath = new PathString("/Logout"); 
        options.AccessDeniedPath = new PathString("/AccessDeniedPage");
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); 
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error"); 
    app.UseHsts();
}

app.UseHttpsRedirection(); 
app.UseStaticFiles();

app.UseRouting(); 

app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapRazorPages();

app.Run();
