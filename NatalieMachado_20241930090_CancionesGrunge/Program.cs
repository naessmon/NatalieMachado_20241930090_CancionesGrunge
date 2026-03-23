using NatalieMachado_20241930090_CancionesGrunge.Application.Services;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Interfaces;
using NatalieMachado_20241930090_CancionesGrunge.Domain.Services;
using NatalieMachado_20241930090_CancionesGrunge.Infrastructure.Data;

// Natalie Machado
// CTA 20241930090
// Este no es el código original del todo, pues tuve problemas con Visual Basic y tuve que rehacerlo en otra computadora

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar servicios
builder.Services.AddSingleton<ICancionRepository, CancionRepository>();
builder.Services.AddScoped<CancionDomainService>();
builder.Services.AddScoped<CancionService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
