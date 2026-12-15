using System.Text.Json.Serialization;
using CMaps.Data;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

var builder = WebApplication.CreateBuilder(args);

// Sense opcions: la configuració és a CMapsContext.OnConfiguring
builder.Services.AddDbContext<CMapsContext>();
builder.Services.AddScoped<LlocService>();
builder.Services.AddScoped<RessenyaService>();
builder.Services.AddScoped<ZonaService>();
builder.Services.AddScoped<UsuariService>();

builder.Services.AddControllers(o => o.ModelMetadataDetailsProviders
        .Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters
        .Add(new JsonStringEnumConverter()));

builder.Services.AddCors(o => o.AddPolicy("frontend", p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider
        .GetRequiredService<CMapsContext>();
    ctx.Database.EnsureCreated();   // BD + seed si no existeix
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.Run();