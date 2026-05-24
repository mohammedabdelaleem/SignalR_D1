using Microsoft.AspNetCore.Mvc;
using SignalR_D1.Web.Entities;

namespace SignalR_D1.Web.Controllers;

public class EmployeesController : Controller
{
    public IActionResult Index()
    {
        var emps = EmployeesFakeDB.Employees;
        return View(emps);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Employee());
    }

}
