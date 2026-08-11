using Microsoft.AspNetCore.Builder;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/api/frontend", () => new { domain = "HealthcareTelemedicine", role = "frontend", lang = "C# net8.0" });
app.Run();
