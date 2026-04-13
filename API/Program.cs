using API.Services;
using Application.Interfaces;
using Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ────────────────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AI Career Assistant API",
        Version = "v1",
        Description = "Smart Resume & Job Matching System built with .NET 8 Clean Architecture"
    });
});

// Infrastructure (Repositories + Application Services)
builder.Services.AddInfrastructure(builder.Configuration);

// FileStorageService lives in API layer (IWebHostEnvironment stays here)
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

// CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ─── Pipeline ─────────────────────────────────────────────────────────────────

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // ← must match the name you gave in SwaggerDoc above
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI Career Assistant API v1");

        // ← opens Swagger at http://localhost:5000 directly
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();
app.Run();