using McpManager.Web.Portal.Dtos.Auth;
using Microsoft.AspNetCore.Mvc;

namespace McpManager.Web.Portal.Controllers;

[Route("[controller]/[action]")]
public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginDto loginDto)
    {
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult LockedOut()
    {
        return RedirectToAction("Index", "Home");
    }
}
