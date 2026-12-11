using Microsoft.AspNetCore.Mvc;
using PetCare.Web.Data;
namespace PetCare.Web.Controllers;
public class AccountController : Controller
{
    [HttpGet] public IActionResult Login() => View();
    // Phase 1 demo only: no real authentication. Email decides the role -> dashboard (Part 2 will check DB).
    [HttpPost] public IActionResult Login(string email, string password)
    {
        var u = SampleData.Users.FirstOrDefault(x => x.Email.Equals(email?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (u == null) { ViewBag.Error = "No demo account with this email. Use one of the quick-login buttons below."; return View(); }
        return u.Role switch
        {
            "Veterinarian" => RedirectToAction("Dashboard", "Vet"), "Receptionist" => RedirectToAction("Dashboard", "Reception"),
            "InventoryStaff" => RedirectToAction("Dashboard", "Inventory"), "Admin" => RedirectToAction("Dashboard", "Admin"),
            _ => RedirectToAction("Dashboard", "Owner")
        };
    }
    [HttpGet] public IActionResult Register() => View();
    public IActionResult Logout() => RedirectToAction("Index", "Home");
}
