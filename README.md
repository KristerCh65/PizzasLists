# PizzasLists

API web en ASP.NET Core con una pantalla para manejar la carta de una pizzería. Permite listar, buscar, agregar, editar y borrar pizzas.

**Demo:** https://kristerch65.github.io/PizzasLists/ (GitHub Pages no corre C#, así que la demo guarda los cambios solo en tu navegador)

![Carta de pizzas](docs/carta.png)

Empezó en 2023 como práctica con el tutorial de API web de Microsoft Learn (ContosoPizza). Después le agregué precio, ingredientes, validaciones, base de datos, pantalla y pruebas.

## Con qué está hecho

- C# y ASP.NET Core (.NET 10)
- Entity Framework Core con SQLite
- HTML, CSS y JavaScript, sin librerías
- Swagger para probar la API
- xUnit y GitHub Actions para las pruebas

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download)

## Cómo correrlo

```
git clone https://github.com/KristerCh65/PizzasLists.git
cd PizzasLists
dotnet run --project PizzasWebApi.csproj
```

- Pantalla: http://localhost:5144
- Swagger: http://localhost:5144/swagger

La primera vez se crea `pizzas.db` con dos pizzas de ejemplo. Para empezar de cero, borrá ese archivo.

## API

| Método | Ruta | Qué hace |
| --- | --- | --- |
| GET | `/pizza` | Lista las pizzas |
| GET | `/pizza/{id}` | Muestra una pizza |
| POST | `/pizza` | Agrega una pizza |
| PUT | `/pizza/{id}` | Edita una pizza |
| DELETE | `/pizza/{id}` | Borra una pizza |

Ejemplo para agregar:

```json
{
  "name": "Hawaiana",
  "ingredients": "Jamón, piña, mozzarella",
  "price": 180.50,
  "isGlutenFree": false
}
```

Las tres primeras propiedades son obligatorias y el precio va de 1 a 9999.99.

## Pruebas

```
dotnet test PizzasWebApi.sln
```

La API no tiene inicio de sesión: es una práctica para correr en tu computadora.
