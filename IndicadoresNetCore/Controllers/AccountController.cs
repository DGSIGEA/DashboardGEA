using IndicadoresNetCore.DTO;
using IndicadoresNetCore.Help;
using IndicadoresNetCore.Models;
using IndicadoresNetCore.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndicadoresNetCore.Controllers
{
    [Route("Account")]
    public class AccountController : Controller
    {
        private AccountService _accountService;
        public AccountController(AccountService service)
        { 
            _accountService = service;
        }
        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([FromForm] LoginViewModel userLogin, [FromQuery] string? ReturnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            //consultar el usuario en la base de datos
            UserSessionInfoDto userInfo = await _accountService.Login<UserSessionInfoDto>(userLogin);
            if (string.IsNullOrEmpty(userInfo.d_clave))
            {
                TempData["message"] = "¡La contraseña o usuario no son correctos!";
                return View();
            }

            //guardar información en sesión o algo.
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, userInfo.nombreCompleto),
                new Claim(ClaimTypes.NameIdentifier, userInfo.d_clave),
                new Claim(ClaimTypes.Role, userInfo.rol),
               
            };

            //usuario
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            //datos en session
            //guardar información de la maquina del equipo.
            userInfo.IpMaquina = HttpContext.Request.Headers["X-Forwarded-for"].FirstOrDefault() ?? "";
            userInfo.NombreComputadora = HttpContext.Request.Headers["REMOTE_USER"].FirstOrDefault() ?? "";
            userInfo.Navegador = HttpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "";
            HttpContext.Session.SetObjectAsJson("User", userInfo);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            
         

            if (Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            //redireccionar a el inicio.
            return RedirectToAction("Index", "Home");
            
        }
    }
}
