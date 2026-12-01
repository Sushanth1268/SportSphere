using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SportSphere;
using SportSphere.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped<CampusStore>();
await builder.Build().RunAsync();
