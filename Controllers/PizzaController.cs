using Microsoft.AspNetCore.Mvc;
using PizzasWebApi.Models;
using PizzasWebApi.Services;

namespace PizzasWebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly IPizzaService _service;

    public PizzaController(IPizzaService service)
    {
        _service = service;
    }

    // GET all action
    [HttpGet]
    public async Task<ActionResult<List<Pizza>>> GetAll() => await _service.GetAllAsync();

    // GET by Id action
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Pizza>> Get(int id)
    {
        var pizza = await _service.GetAsync(id);

        if (pizza is null)
            return NotFound();

        return pizza;
    }

    // POST action
    [HttpPost]
    public async Task<IActionResult> Create(Pizza pizza)
    {
        await _service.AddAsync(pizza);
        return CreatedAtAction(nameof(Get), new { id = pizza.Id }, pizza);
    }

    // PUT action
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Pizza pizza)
    {
        if (id != pizza.Id)
            return BadRequest();

        return await _service.UpdateAsync(pizza) ? NoContent() : NotFound();
    }

    // DELETE action
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
