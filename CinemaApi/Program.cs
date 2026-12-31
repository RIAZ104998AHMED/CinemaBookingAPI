using CinemaApi.Data;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Patterns.Strategy;
using CinemaApi.Services;
using CinemaApi.Patterns.TemplateMethod;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CinemaDb")
    ?? throw new InvalidOperationException("CinemaDb connection string is missing.");

builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseNpgsql(connectionString));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


// T1: Register ticket pricing strategies.
builder.Services.AddScoped<ITicketPricingStrategy, AdultPricingStrategy>();

builder.Services.AddScoped<ITicketPricingStrategy, StudentPricingStrategy>();

builder.Services.AddScoped<ITicketPricingStrategy, ChildPricingStrategy>();

builder.Services.AddScoped<ITicketPricingStrategy, SeniorPricingStrategy>();

// Register the ticket pricing service.
builder.Services.AddScoped<TicketPricingService>();

builder.Services.AddScoped<JsonScheduleImporter>();
builder.Services.AddScoped<CsvScheduleImporter>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Cinema Booking API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Initialize the cinema database
// with required test data.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<CinemaDbContext>();

    await CinemaDbSeeder.SeedAsync(db);
}

app.Run();
