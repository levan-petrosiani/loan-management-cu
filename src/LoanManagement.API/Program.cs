using LoanManagement.API.Extensions;
using LoanManagement.API.Middleware;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddSwaggerWithAuth();

var app = builder.Build();

// Auto-create DB on startup (dev convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware pipeline
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Loan Management API v1");
    c.RoutePrefix = string.Empty; // Swagger at root
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
