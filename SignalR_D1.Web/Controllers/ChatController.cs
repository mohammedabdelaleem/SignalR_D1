using Microsoft.AspNetCore.Mvc;

namespace SignalR_D1.Web.Controllers;

public class ChatController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
