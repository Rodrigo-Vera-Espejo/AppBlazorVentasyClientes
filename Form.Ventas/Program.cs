using Form.Ventas;
using Form.Ventas.Services;
using Form.Ventas.Services.ServicesCliente;
using Form.Ventas.Services.ServicesSucursal;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<EmpleadoService>();
builder.Services.AddScoped<CiudadService>();
builder.Services.AddScoped<JefeService>();


builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<RepresentanteService>();

builder.Services.AddScoped<SucursalService>();



await builder.Build().RunAsync();
