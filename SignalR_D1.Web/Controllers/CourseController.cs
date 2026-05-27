using Microsoft.AspNetCore.Mvc;
using SignalR_D1.Web.Entities;

namespace SignalR_D1.Web.Controllers;

public class CourseController : Controller
{
    public IActionResult Index()
    {
        return View(CoursesFakeDB.Courses);
    }

    public IActionResult Create()
    {
        return View();
    }
}
