using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class ReceptionController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult Appointments() => View();
    public IActionResult Emergency() => View();
    public IActionResult Search() => View();
    public IActionResult Register() => View();
    public IActionResult CheckIn() => View();
    public IActionResult StaffAvailability() => View();
}
