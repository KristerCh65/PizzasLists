using System.ComponentModel.DataAnnotations;

namespace PizzasWebApi.Models;

public class Pizza
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Escribí el nombre de la pizza.")]
    [StringLength(60, ErrorMessage = "El nombre puede tener hasta 60 letras.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Escribí los ingredientes.")]
    [StringLength(200, ErrorMessage = "Los ingredientes pueden tener hasta 200 letras.")]
    public string Ingredients { get; set; } = "";

    [Range(typeof(decimal), "1", "9999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "El precio debe estar entre 1 y 9999.99.")]
    public decimal Price { get; set; }

    public bool IsGlutenFree { get; set; }
}
