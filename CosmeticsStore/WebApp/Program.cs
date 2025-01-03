using Microsoft.AspNetCore.Authentication.Cookies;
using Manager;
using DataAcceessLayer;
using Manager.EmailStrategy;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

//Manager classes
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<OrderManager>();
builder.Services.AddScoped<CategoryManager>();
builder.Services.AddScoped<AlgorithmManager>();
builder.Services.AddScoped<ReviewManager>();


// DAO interfaces and implementations
builder.Services.AddScoped<IUserDAO, UserDAO>();
builder.Services.AddScoped<IProductDAO, ProductDAO>();
builder.Services.AddScoped<IOrderDAO, OrderDAO>();
builder.Services.AddScoped<ICategoryDAO, CategoryDAO>();
builder.Services.AddScoped<IReviewDAO, ReviewDAO>();

// Email strategy for sending registration email
builder.Services.AddScoped<IEmailStrategy, RegistrationEmailStrategy>();


builder.Services.AddRazorPages();

// Configure authentication using cookie-based authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new PathString("/Login"); 
        options.LogoutPath = new PathString("/Logout"); 
        options.AccessDeniedPath = new PathString("/AccessDeniedPage");
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); 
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
