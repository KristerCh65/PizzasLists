using Microsoft.EntityFrameworkCore;
using PizzasWebApi.Data;
using PizzasWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<PizzaContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("Pizzas")));
builder.Services.AddScoped<IPizzaService, PizzaService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Crea la base de datos con las pizzas de ejemplo si todavía no existe
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<PizzaContext>().Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Pantalla web (carpeta wwwroot)
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
