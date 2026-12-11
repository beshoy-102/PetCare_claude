using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class AdminController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult Users() => View();
    public IActionResult Staff() => View();
    public IActionResult Specializations() => View();
    public IActionResult Schedules() => View();
    public IActionResult ServicesHours() => View();
    public IActionResult Appointments() => View();
    public IActionResult Inventory() => View();
    public IActionResult Publications() => View();
    public IActionResult LostFound() => View();
    public IActionResult Matches() => View();
    public IActionResult Reports() => View();
}
