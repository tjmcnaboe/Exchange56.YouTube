using DemoBlazorWasm;
using Exchange56.YouTube.RadzenComponents;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure YouTube services from RCL
var apiBaseUrl = "https://localhost:7163";
builder.Services.AddRadzenYouTubeServices(apiBaseUrl);

// Add Radzen services
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();
