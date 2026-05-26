using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KeycloakDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace KeycloakDemo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        var isAdmin = User.IsInRole("Admin");
        var allRoles = User.Claims
            .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        ViewBag.IsAdmin = isAdmin;
        ViewBag.AllRoles = allRoles;
        return View();
    }

    [Authorize(Roles = "User")]
    public IActionResult Dashboard()
    {
        return View();
    }

    [Authorize(Roles = "Subscriber")]
    public IActionResult Secret()
    {
        return View();
    }
    [Authorize(Roles = "Admin, User, Subscriber")]
    public IActionResult Profile()
    {
        return View();
    }
    public IActionResult Login()
    {
        return Challenge(new AuthenticationProperties
        {
            RedirectUri = "/"
        });
    }

    public IActionResult Logout()
    {
        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = "/"
            },
            CookieAuthenticationDefaults.AuthenticationScheme, 
            OpenIdConnectDefaults.AuthenticationScheme
            );
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
