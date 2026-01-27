using CentiroHomeAssignment.API.Middleware;
using CentiroHomeAssignment.Application.DataLoaders;
using CentiroHomeAssignment.Application.Services;
using CentiroHomeAssignment.Application.Validation;
using CentiroHomeAssignment.Domain.Interfaces;
using CentiroHomeAssignment.Infrastructure.Data;
using CentiroHomeAssignment.Infrastructure.DataLoaders;
using CentiroHomeAssignment.Infrastructure.Repositories;
using CentiroHomeAssignment.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Localhost", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5001", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register Entity Framework Core with In-Memory Database
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseInMemoryDatabase("OrdersDb"));

// Register data loaders
builder.Services.AddSingleton<IDataLoader, CsvDataLoader>();

// Register repository
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Register validation services
builder.Services.AddScoped<IOrderValidator, OrderValidator>();

// Register service layers
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddTransient<DataSeeder>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

// Global exception handling middleware
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseCors("Localhost");

app.UseAuthorization();

app.MapControllers();

// Seed the database with initial data
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}

app.Run();
