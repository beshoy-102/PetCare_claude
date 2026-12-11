using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class OwnerController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult MyPets() => View();
    public IActionResult PetDetails(int id = 1) => View(id);
    public IActionResult BookAppointment() => View();
    public IActionResult MyAppointments() => View();
    public IActionResult MedicalHistory(int id = 1) => View(id);
    public IActionResult Vaccinations(int id = 1) => View(id);
    public IActionResult LostFoundReports() => View();
    public IActionResult Profile() => View();
}
