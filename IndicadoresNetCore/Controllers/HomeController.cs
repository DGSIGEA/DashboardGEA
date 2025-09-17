using IndicadoresNetCore.DTO;
using IndicadoresNetCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace IndicadoresNetCore.Controllers
{
    [Authorize]
    [Route("Home")]
    public class HomeController : Controller
    {
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            try {
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, "https://eservicios2.aguascalientes.gob.mx/geawsns/api/gea/ptl/ws/dashboard");
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", "YXBpcGdlYTo3QkQlazh1OUA9");
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var data = await response.Content.ReadAsStringAsync();
                DashboardDto? dashboardDto = JsonConvert.DeserializeObject<DashboardDto>(data);
                if (dashboardDto is null)
                {
                    TempData["message"] = "¡No se ha podido obtener los indicadores!";
                    return View();
                }

                return View(dashboardDto);
            }
            catch (HttpRequestException ex) {
                TempData["message"] = "¡Ha sucedido un error al momento de obtener la información!";
                Console.WriteLine(ex.Message);
                return View();
            }

        }
    }
}