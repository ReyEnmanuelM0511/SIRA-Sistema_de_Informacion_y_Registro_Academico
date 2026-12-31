using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SIRA.Client;
using SIRA.Services.HttpServices;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:53378") });

builder.Services.AddScoped<EstudiantesHttpServices>();
builder.Services.AddBlazorBootstrap();

await builder.Build().RunAsync();
