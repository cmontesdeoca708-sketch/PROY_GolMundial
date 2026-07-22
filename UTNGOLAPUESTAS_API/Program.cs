using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Data;
using ProyectoUTNGOLApi.Repositories;
using ProyectoUTNGOLApi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApuestasDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});
// ==============================
// Controllers
// ==============================

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Evita el error "object cycle detected" cuando EF Core
        // carga entidades con navegaciones bidireccionales
        // (ej: Billetera.Transacciones <-> Transaccion.Billetera)
        opts.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

        // Serializa enums como strings ("PENDIENTE", "GANADA", "PERDIDA")
        // en lugar de números (0, 1, 2). El frontend usa .toLowerCase()
        // sobre el valor, por lo que requiere un string.
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ==============================
// Swagger
// ==============================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "UTNGOL Apuestas API",
        Version = "v1",
        Description = "Backend de apuestas para el torneo UTN GolMundial 2026"
    });
});

// ==============================
// Repositories
// ==============================

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IPrediccionRepository, PrediccionRepository>();

builder.Services.AddScoped<IBilleteraRepository, BilleteraRepository>();

builder.Services.AddScoped<ITransaccionRepository, TransaccionRepository>();

// ==============================
// Services
// ==============================

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPrediccionService, PrediccionService>();

builder.Services.AddScoped<IBilleteraService, BilleteraService>();

builder.Services.AddScoped<ILiquidacionService, LiquidacionService>();

builder.Services.AddScoped<IRankingService, RankingService>();

builder.Services.AddScoped<IBonoService, BonoService>();

// ==============================
// HttpClient (cliente externo de estadísticas)
// ==============================

// Se elimina la inyección de IEstadisticasClient ya que ahora se consulta directo de la DB

// ==============================
// CORS
// ==============================

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ==============================
// Middleware
// ==============================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CorsPolicy");

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ==============================
// Ejecutar migraciones y seed
// ==============================

using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider.GetRequiredService<ApuestasDbContext>();

    context.Database.Migrate();

    var ruta = Path.Combine(
        AppContext.BaseDirectory,
        "Seed",
        "seed-utn-golmundial-2026.json");

    await SeedLoader.CargarAsync(context, ruta);
}

app.Run();
