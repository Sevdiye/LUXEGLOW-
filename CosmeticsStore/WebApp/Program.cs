using Microsoft.AspNetCore.Authentication.Cookies;
using Manager;
using DataAcceessLayer;
using Manager.EmailStrategy;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Register services in the Dependency Injection (DI) container
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<OrderManager>();
builder.Services.AddScoped<CategoryManager>();
builder.Services.AddScoped<AlgorithmManager>(); 

// DAO interfaces and implementations
builder.Services.AddScoped<IUserDAO, UserDAO>();
builder.Services.AddScoped<IProductDAO, ProductDAO>();
builder.Services.AddScoped<IOrderDAO, OrderDAO>();
builder.Services.AddScoped<ICategoryDAO, CategoryDAO>();

// Email strategy for sending registration email
builder.Services.AddScoped<IEmailStrategy, RegistrationEmailStrategy>();

// Add services to the container for Razor Pages
builder.Services.AddRazorPages();

// Configure authentication using cookie-based authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new PathString("/Login"); // Redirect to Login page
        options.LogoutPath = new PathString("/Logout"); // Redirect to Logout page
        options.AccessDeniedPath = new PathString("/AccessDeniedPage"); // Redirect if access denied
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiration time
    });

// Create the application
var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error"); // Use custom error page
    app.UseHsts(); // Enforce HTTPS in production
}

app.UseHttpsRedirection(); // Redirect HTTP to HTTPS
app.UseStaticFiles(); // Serve static files like images, CSS, etc.

app.UseRouting(); // Set up routing for Razor Pages

app.UseAuthentication(); // Enable authentication
app.UseAuthorization(); // Enable authorization

// Map Razor Pages
app.MapRazorPages();

// Run the application
app.Run();
