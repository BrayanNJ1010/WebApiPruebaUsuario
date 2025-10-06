var builder = WebApplication.CreateBuilder(args);

// ==================== Servicios ==================== //
builder.Services.AddControllersWithViews();

// Registrar HttpClient para UsuariosController
builder.Services.AddHttpClient();

// (Opcional) Si tu frontend y backend están en distintos puertos, habilitar CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://localhost:7077") // backend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ==================== Pipeline ==================== //
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Habilitar CORS
app.UseCors();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
