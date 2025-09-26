using VideoJuegosAPI.Bussiness.Implements;
using VideoJuegosAPI.Bussiness.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/// Inyeccion de configuracion y servicios propios
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddScoped<IVideoJuegos, ImpVideoJuegos>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
