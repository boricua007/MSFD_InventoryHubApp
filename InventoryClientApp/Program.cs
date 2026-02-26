// Activity 4: Client Configuration for Optimized API Integration
// Copilot Contribution: Generated WebAssembly host configuration with proper using statements
// Efficiency Improvement: Auto-suggested HttpClient registration pattern for API communication

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using InventoryClientApp;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Copilot Optimization: Configured HttpClient with BaseAddress for cleaner API calls
// Performance: Scoped lifetime ensures proper resource management in Blazor WebAssembly
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5286") });

await builder.Build().RunAsync();
