// using Consul;
using Prometheus;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);

// Voeg controllers, Swagger en authorization toe
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization(); // Fix voor de authorization fout

// Prometheus configuratie
builder.Services.AddSingleton<CollectorRegistry>(Prometheus.Metrics.DefaultRegistry);
builder.Services.AddMetricServer(options => { });

// Voeg Consul-client toe als service
/*
builder.Services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(consulConfig =>
{
    consulConfig.Address = new Uri("http://consul:8500");
}));
*/

// Voeg HttpClient toe voor service discovery
builder.Services.AddHttpClient();

var app = builder.Build();

// Haal Consul-client op
/*
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
var consulClient = app.Services.GetRequiredService<IConsulClient>();

lifetime.ApplicationStarted.Register(async () =>
{
    var server = app.Services.GetRequiredService<IServer>();
    var addressFeature = server.Features.Get<IServerAddressesFeature>();
    var address = addressFeature?.Addresses.FirstOrDefault()?.Replace("[::]", "0.0.0.0");

    if (!string.IsNullOrEmpty(address))
    {
        var uri = new Uri(address);
        var registration = new AgentServiceRegistration
        {
            ID = $"apigateway-{Guid.NewGuid()}",
            Name = "apigateway",
            Address = "apigateway", // Docker container naam gebruiken
            Port = uri.Port,
            Tags = new[] { "api-gateway", "proxy" },
            Check = new AgentServiceCheck
            {
                HTTP = $"http://apigateway:{uri.Port}/health",
                Interval = TimeSpan.FromSeconds(10),
                Timeout = TimeSpan.FromSeconds(5)
            }
        };

        await consulClient.Agent.ServiceRegister(registration);
        Console.WriteLine($"API Gateway geregistreerd bij Consul op apigateway:{uri.Port}");
    }
});

lifetime.ApplicationStopping.Register(async () =>
{
    await consulClient.Agent.ServiceDeregister("apigateway");
    Console.WriteLine("API Gateway verwijderd uit Consul");
});
*/

// Health Check Endpoint
app.MapGet("/health", () => Results.Ok("Healthy"));

// Middleware setup
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseMetricServer();
app.UseHttpMetrics();


app.Run();
