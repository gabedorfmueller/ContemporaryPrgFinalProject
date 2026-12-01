using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApiDocument();   // NSwag

var app = builder.Build();

app.UseOpenApi();      // NSwag
app.UseSwaggerUi();    // NSwag page at /swagger

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();