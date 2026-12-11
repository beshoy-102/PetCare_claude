using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class VetController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult Appointments() => View();
    public IActionResult PetProfile(int id = 1) => View(id);
    public IActionResult RecordManagement() => View();
    public IActionResult Treatments() => View();
    public IActionResult Vaccination() => View();
    public IActionResult Availability() => View();
    public IActionResult Schedule() => View();
}
