using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class InventoryController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult Medications() => View();
    public IActionResult Vaccines() => View();
    public IActionResult Stock() => View();
    public IActionResult Alerts() => View();
}
