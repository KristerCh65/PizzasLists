using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PizzasWebApi.Models;
using Xunit;

namespace PizzasWebApi.Tests;

// Cada prueba usa su propio archivo SQLite temporal
public sealed class PizzaApiTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"pizzas-{Guid.NewGuid():N}.db");
    private readonly List<IDisposable> _servers = new();

    private HttpClient StartServer()
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            b.UseSetting("ConnectionStrings:Pizzas", $"Data Source={_dbPath};Pooling=False"));
        _servers.Add(factory);
        return factory.CreateClient();
    }

    private static Pizza NewPizza() => new()
    {
        Name = "Hawaiana",
        Ingredients = "Jamón, piña, mozzarella",
        Price = 180.50m
    };

    [Fact]
    public async Task Lista_las_pizzas_de_ejemplo()
    {
        var pizzas = await StartServer().GetFromJsonAsync<List<Pizza>>("/pizza");
        Assert.Equal(new[] { "Classic Italian", "Veggie" }, pizzas!.Select(p => p.Name));
    }

    [Fact]
    public async Task Crea_edita_y_borra()
    {
        var client = StartServer();

        var response = await client.PostAsJsonAsync("/pizza", NewPizza());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var pizza = (await response.Content.ReadFromJsonAsync<Pizza>())!;
        Assert.Equal(3, pizza.Id);

        pizza.Price = 210m;
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync($"/pizza/{pizza.Id}", pizza)).StatusCode);
        Assert.Equal(210m, (await client.GetFromJsonAsync<Pizza>($"/pizza/{pizza.Id}"))!.Price);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/pizza/{pizza.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/pizza/{pizza.Id}")).StatusCode);
    }

    [Fact]
    public async Task Conserva_los_datos_al_reiniciar()
    {
        await StartServer().PostAsJsonAsync("/pizza", NewPizza());

        var saved = await StartServer().GetFromJsonAsync<Pizza>("/pizza/3");

        Assert.Equal("Hawaiana", saved!.Name);
        Assert.Equal(180.50m, saved.Price);
    }

    [Theory]
    [InlineData("", "Queso", 100)]
    [InlineData("   ", "Queso", 100)]
    [InlineData("Margarita", "", 100)]
    [InlineData("Margarita", "Queso", 0)]
    [InlineData("Margarita", "Queso", -5)]
    [InlineData("Margarita", "Queso", 10000)]
    public async Task Rechaza_datos_invalidos(string name, string ingredients, int price)
    {
        var client = StartServer();
        var response = await client.PostAsJsonAsync("/pizza", new Pizza { Name = name, Ingredients = ingredients, Price = price });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(2, (await client.GetFromJsonAsync<List<Pizza>>("/pizza"))!.Count);
    }

    [Fact]
    public async Task Responde_404_y_400()
    {
        var client = StartServer();
        var pizza = NewPizza();
        pizza.Id = 99;

        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsJsonAsync("/pizza/99", pizza)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/pizza/1", pizza)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/pizza/99")).StatusCode);
    }

    [Fact]
    public async Task Muestra_la_pantalla_web_y_swagger()
    {
        var client = StartServer();
        Assert.Contains("<title>", await client.GetStringAsync("/"));
        Assert.Contains("Ingredients", await client.GetStringAsync("/swagger/v1/swagger.json"), StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        _servers.ForEach(s => s.Dispose());
        File.Delete(_dbPath);
    }
}
