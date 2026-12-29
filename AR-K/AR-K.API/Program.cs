var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Cadena de conexión desde appsettings.json
var cadenaSql = builder.Configuration.GetConnectionString("CadenaSQL")!;

// Registro de servicios de la arquitectura en 4 capas (Usuarios)
builder.Services.AddScoped(sp => new AR_K.DAL.Data.UsuarioRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.UsuarioService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.MiembroRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.MiembroService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.ProyectoRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.ProyectoService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.CategoriaRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.CategoriaService>();

builder.Services.AddScoped(sp => new AR_K.DAL.Data.TipoVentaRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.TipoVentaService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.IngresoRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.IngresoService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.GastoRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.GastoService>();
builder.Services.AddScoped(sp => new AR_K.DAL.Data.BitacoraRepository(cadenaSql));
builder.Services.AddScoped<AR_K.BLL.Services.BitacoraService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();