using DemoBlazorWasm;
using DemoBlazorWasm.Services;
using Exchange56.YouTube.Common.Interfaces;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient with API server base URL
var apiBaseUrl = "https://localhost:7163";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Register read-only services for WASM
builder.Services.AddScoped<IVideoServiceReadOnly, HttpClientVideoService>();
builder.Services.AddScoped<IPlaylistServiceReadOnly, HttpClientPlaylistService>();

// Add Radzen services
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();
