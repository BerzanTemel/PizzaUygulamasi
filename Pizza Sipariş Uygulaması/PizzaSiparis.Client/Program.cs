using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PizzaSiparis.Client;
using PizzaSiparis.Client.Services;
using Blazored.LocalStorage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

builder.Services.AddScoped<PizzaService>();
builder.Services.AddScoped<CartState>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddBlazoredLocalStorage();

await builder.Build().RunAsync();
