// Controllers/HomeController.cs
// A "Controller" handles what happens when a user visits a URL.
// It fetches data and passes it to the correct View (HTML page).

using Microsoft.AspNetCore.Mvc;  // Gives us access to "Controller" and "IActionResult"
using StudentApp.Models;         // Lets us use the "Student" class we created

namespace StudentApp.Controllers
{
    // "HomeController" handles all routes starting with "/Home/"
    // Because it inherits from "Controller", it gets all MVC features
    public class HomeController : Controller
    {
        // ---------------------------------------------------------------
        // INDEX ACTION
        // Runs when user visits: http://localhost:5000/ OR /Home/Index
        // ---------------------------------------------------------------
        public IActionResult Index()
        {
            // "List<Student>" = a collection of Student objects
            // We are hardcoding data here (no database yet)
            // In real projects, this would come from a database or API
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Saiteja",  Course = "Azure DevOps",    Year = 1 },
                new Student { Id = 2, Name = "Ravi",     Course = "Cloud Computing", Year = 2 },
                new Student { Id = 3, Name = "Priya",    Course = "Kubernetes",      Year = 1 },
                new Student { Id = 4, Name = "Anil",     Course = "Terraform",       Year = 3 },
                new Student { Id = 5, Name = "Sneha",    Course = "Docker",          Year = 2 },
            };

            // "View(students)" does two things:
            // 1. Tells ASP.NET to render Views/Home/Index.cshtml
            // 2. Passes the "students" list to that page so it can display it
            return View(students);
        }

        // ---------------------------------------------------------------
        // ABOUT ACTION
        // Runs when user visits: http://localhost:5000/Home/About
        // ---------------------------------------------------------------
        public IActionResult About()
        {
            // No data needed for this page, just render the view
            return View();
        }

        // ---------------------------------------------------------------
        // ERROR ACTION
        // Runs automatically when any unhandled error occurs in the app
        // ---------------------------------------------------------------
        public IActionResult Error()
        {
            return View();
        }
    }
}
