using Microsoft.AspNetCore.Mvc;
using CatalogApiMvc.Models;
using CatalogApiMvc.Repository;

namespace CatalogApiMvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController: ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(products);
    }
    [HttpPost]
    public IActionResult Insert()
    {
        Console.WriteLine("Products inserted!");
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update()
    {
        Console.WriteLine("Product Updated!");
        return Ok();
    }
    [HttpDelete("{id}")]
    public IActionResult Delete()
    {
        Console.WriteLine("Products Removed");
        return Ok();
    }

}