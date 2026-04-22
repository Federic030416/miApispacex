using miApi.Services;
using miApi.Providers;

var builder = WebApplication.CreateBuilder(args);

// Registrar los controllers
builder.Services.AddControllers();

// Registrar los servicios con inyección de dependencias
builder.Services.AddHttpClient<SpaceXProvider>();

builder.Services.AddSingleton<PersonaMemoriaService>();
builder.Services.AddScoped<PersonaArchivoService>();
builder.Services.AddScoped<LanzamientoService>();

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "API de Personas y Lanzamientos",
        Version = "v3",
        Description = "API RESTful con spacex."
    });
});

// Configurar CORS
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Habilitar Swagger siempre
app.UseSwagger();
app.UseSwaggerUI(opciones =>
{
    opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "API Minimalista v1");
    opciones.RoutePrefix = string.Empty; // Swagger abre en la raíz
});

// Habilitar CORS
app.UseCors("PermitirTodo");

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
