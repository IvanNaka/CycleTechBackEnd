using CycleTechAPI.Repositories;
using CycleTechAPI.Services;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CycleTechDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


// Register repositories
builder.Services.AddScoped<RelatorioRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<AdministradorRepository>();
builder.Services.AddScoped<OperadorRepository>();
builder.Services.AddScoped<ComunidadeRepository>();
builder.Services.AddScoped<MaterialRepository>();
builder.Services.AddScoped<ColetaRepository>();
builder.Services.AddScoped<PontoColetaRepository>();

// Register services
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<AdministradorService>();
builder.Services.AddScoped<OperadorService>();
builder.Services.AddScoped<ComunidadeService>();
builder.Services.AddScoped<MaterialService>();
builder.Services.AddScoped<ColetaService>();
builder.Services.AddScoped<PontoColetaService>();
builder.Services.AddScoped<RelatorioService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
