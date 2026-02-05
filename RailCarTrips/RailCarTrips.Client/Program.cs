using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RailCarTrips.Client.Api;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// TODO: load API Url from appsettings
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5281") });
builder.Services.AddScoped<TripsApiClient>();


await builder.Build().RunAsync();
