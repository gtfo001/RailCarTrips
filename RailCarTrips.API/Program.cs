using Microsoft.EntityFrameworkCore;
using RailCarTrips.API;
using RailCarTrips.API.Helpers;
using RailCarTrips.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITimeZoneConverter, TimeZoneConverter>();
builder.Services.AddScoped<IEventImportService, EventImportService>();

//TODO: maybe I over-architected a bit for what this needed.  Ran into issues getting the API to play nicely and found I had to do this.
//  Still learned something valuable ;-)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",    // TODO: restrict in to Client URL only.
        builder => builder.AllowAnyOrigin() 
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

builder.Services.AddDbContext<RailDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RailDb")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowSpecificOrigin");
app.UseAuthorization();

app.MapControllers();

app.Run();
