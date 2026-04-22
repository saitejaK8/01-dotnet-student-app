// Program.cs
// This is the ENTRY POINT of the application.
// Think of it as the "main switch" that starts everything.
// In .NET 8, this file replaces the old Startup.cs

// ============================================================
// SECTION 1: Create the application builder
// "builder" is used to register services the app needs
// ============================================================
var builder = WebApplication.CreateBuilder(args);

// Register the MVC framework as a service
// This enables Controllers + Views to work
// Without this line, our HomeController would not work
builder.Services.AddControllersWithViews();

// ============================================================
// SECTION 2: Build the application
// After registering all services above, we "build" the app
// ============================================================
var app = builder.Build();

// ============================================================
// SECTION 3: Configure the HTTP request pipeline (middleware)
// Middleware = steps every request goes through, in order
// ============================================================

// If we are NOT in development mode (e.g., in Production on Azure):
// - Use a friendly error page instead of showing raw error details
// - Use HTTPS strictly
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Redirect errors to our Error action
    app.UseHsts();                          // Force HTTPS (security best practice)
}

// Redirect HTTP requests to HTTPS automatically
app.UseHttpsRedirection();

// Serve static files (CSS, JS, images from wwwroot folder)
app.UseStaticFiles();

// Enable routing — allows the app to map URLs to Controllers
app.UseRouting();

// Enable authorization middleware (needed even if not using auth right now)
app.UseAuthorization();

// ============================================================
// SECTION 4: Define default URL routing pattern
// Pattern: /{controller}/{action}/{id?}
// Default: HomeController → Index action
// Example: /Home/About → HomeController.About()
// ============================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
//          ↑ Default controller    ↑ Default action  ↑ Optional ID parameter

// Start the application and listen for requests
app.Run();
