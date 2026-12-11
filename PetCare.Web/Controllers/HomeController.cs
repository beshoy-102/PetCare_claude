using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult Services() => View();
    public IActionResult Team() => View();
    public IActionResult Catalog() => View();
    public IActionResult Research() => View();
    public IActionResult LostFound() => View();
    public IActionResult Error() => Content("Something went wrong.");
}
