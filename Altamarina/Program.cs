using Altamarina.Data;
using Altamarina.Middleware;
using Altamarina.Repositories;
using Altamarina.Services;
using Microsoft.EntityFrameworkCore;
using Altamarina.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AltDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ITicketRepository, TicketService>();
builder.Services.AddScoped<IComentarioRepository, ComentarioService>();
builder.Services.AddScoped<IReporteRepository, ReporteService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseMiddleware<ExceptionMiddleware>();

app.Run();
