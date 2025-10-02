using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
// using Consul; // ← voorlopig niet nodig
using System.Linq;

namespace Slap_api_gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserServiceProxyController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        // private readonly IConsulClient _consulClient;

        public UserServiceProxyController(IHttpClientFactory httpClientFactory/*, IConsulClient consulClient*/)
        {
            _httpClientFactory = httpClientFactory;
            // _consulClient = consulClient;
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUsers()
        {
            // 🧪 Voor nu gewoon een directe call naar de service via ClusterIP:
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://userservice:8081/api/user");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }

            return StatusCode((int)response.StatusCode);

            /*
            // 🔎 Vraag Consul welke instanties van 'userservice' er zijn
            var services = await _consulClient.Agent.Services();
            var userServices = services.Response.Values
                .Where(s => s.Service == "userservice")
                .ToList();

            if (!userServices.Any())
            {
                return Problem("Geen actieve userservice gevonden.");
            }

            // 🔄 Load balancing: Kies een willekeurige instantie
            var selectedService = userServices[new Random().Next(userServices.Count)];

            // 📨 Stuur de request naar de geselecteerde service
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://{selectedService.Address}:{selectedService.Port}/api/user");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }

            return StatusCode((int)response.StatusCode);
            */
        }
    }
}
