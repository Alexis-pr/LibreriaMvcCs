using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AdminLibrary.DTOs;
using AdminLibrary.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AdminLibrary.Models;
using Microsoft.AspNetCore.Authorization;



[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = _authService.ValidateUser(dto.Email, dto.Password);

        if (user == null)
        {
            ViewBag.Error = "Credenciales inválidas";
            return View();
        }

        // Crear identidad
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username), // 👈 ahora será el nombre
            new Claim(ClaimTypes.Email, user.Email),    // opcional
            new Claim("UserId", user.id.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // Crear cookie
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        return RedirectToAction("Index", "Book");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
    
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

   
    [HttpPost]
    public IActionResult Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }
        
        if (dto.Password != dto.ConfirmPassword)
        {
            ModelState.AddModelError("", "Las contraseñas no coinciden");
            return View(dto);
        }

        try
        {
            _authService.Add(dto);  
        }
        catch (Exception e)
        {
            return Content(e.InnerException?.Message ?? e.Message);
        }
       
        return RedirectToAction("Login");
    }
    
    
    
    
    
}