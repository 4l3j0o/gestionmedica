using GestionMedica.Infrastructure.Data;
using GestionMedica.Domain.Interfaces;
using GestionMedica.Infrastructure.Repositories;
using GestionMedica.Aplication.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// DbContext
builder.Services.AddDbContext<GestionMedicaDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Conection")));

// Repositories
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IUsuarioRolRepository, UsuarioRolRepository>();
builder.Services.AddScoped<IPersonalMedicoRepository, PersonalMedicoRepository>();
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IMedicoEspecialidadRepository, MedicoEspecialidadRepository>();
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IConsultaRepository, ConsultaRepository>();
builder.Services.AddScoped<ITriajeRepository, TriajeRepository>();
builder.Services.AddScoped<IAtencionMedicaRepository, AtencionMedicaRepository>();
builder.Services.AddScoped<IDiagnosticoRepository, DiagnosticoRepository>();
builder.Services.AddScoped<IDiagnosticoAtencionRepository, DiagnosticoAtencionRepository>();
builder.Services.AddScoped<IMetodoPagoRepository, MetodoPagoRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

// Services
builder.Services.AddScoped<PersonaService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<RolService>();
builder.Services.AddScoped<UsuarioRolService>();
builder.Services.AddScoped<PersonalMedicoService>();
builder.Services.AddScoped<EspecialidadService>();
builder.Services.AddScoped<MedicoEspecialidadService>();
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<ConsultaService>();
builder.Services.AddScoped<TriajeService>();
builder.Services.AddScoped<AtencionMedicaService>();
builder.Services.AddScoped<DiagnosticoService>();
builder.Services.AddScoped<DiagnosticoAtencionService>();
builder.Services.AddScoped<MetodoPagoService>();
builder.Services.AddScoped<FacturaService>();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    // Enable middleware to serve generated Swagger as a JSON endpoint.
    app.UseSwagger();
    // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
    // specifying the Swagger JSON endpoint.
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestionMedica API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
