using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Database connection

builder.Services.AddScoped<IDbConnection>(sp => new SqlConnection(builder.Configuration
            .GetConnectionString("MoviesContext")));


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Creating a CORS policy to allow requests from the frontend application
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFireworksPublicUI", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowFireworksPublicUI");

app.UseAuthorization();

app.MapControllers();

app.Run();