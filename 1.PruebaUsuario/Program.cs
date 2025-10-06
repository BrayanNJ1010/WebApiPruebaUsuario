using _2.BusinnesPruebaUsuario;
using _3.DataPruebaUsuario;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ==================== Servicios ==================== //
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Usuarios", Version = "v1" });
});

// CORS para permitir que el frontend acceda a la API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://localhost:5000") // tu frontend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Cadena de conexión y DI
var sqlString = builder.Configuration.GetConnectionString("sqlString");
builder.Services.AddScoped<UsuarioDB>(c => new UsuarioDB(sqlString!));
builder.Services.AddScoped<UsuariosBussines>();

var app = builder.Build();

// ==================== Pipeline ==================== //
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Usuarios V1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz: https://localhost:7077/
    });
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
