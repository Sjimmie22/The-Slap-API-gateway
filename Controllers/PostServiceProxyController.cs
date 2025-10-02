using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
// using Consul;
using System.Linq;

namespace Slap_api_gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostServiceProxyController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        // private readonly IConsulClient _consulClient;

        public PostServiceProxyController(IHttpClientFactory httpClientFactory/*, IConsulClient consulClient*/)
        {
            _httpClientFactory = httpClientFactory;
            // _consulClient = consulClient;
        }

        [HttpGet("post")]
        public async Task<IActionResult> GetPosts()
        {
            // 🧪 Directe call naar Kubernetes service name (ClusterIP)
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://postservice:8080/api/post");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }

            return StatusCode((int)response.StatusCode);

            /*
            // 🔎 Vraag Consul welke instanties van 'postservice' er zijn
            var services = await _consulClient.Agent.Services();
            var postServices = services.Response.Values
                .Where(s => s.Service == "postservice")
                .ToList();

            if (!postServices.Any())
            {
                return Problem("Geen actieve postservice gevonden.");
            }

            // 🔄 Load balancing: Kies een willekeurige instantie
            var selectedService = postServices[new Random().Next(postServices.Count)];

            // 📨 Stuur de request naar de geselecteerde service
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"http://{selectedService.Address}:{selectedService.Port}/api/post");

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
