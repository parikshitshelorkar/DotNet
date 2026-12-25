using Microsoft.AspNetCore.Mvc;
using CatalogApiMvc.Models;

namespace CatalogApiMvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController: ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 55000 },
            new Product { Id = 2, Name = "Mobile", Price = 25000 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500 },
            new Product { Id = 4, Name = "Mouse", Price = 500 },
            new Product { Id = 5, Name = "Monitor", Price = 12000 }
        };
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