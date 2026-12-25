using System.Data.Common;

namespace CatalogApiMvc.Models;

public class Product
{
    public int Id {get; set;}
    public string Name {get; set;}
    public double Price {get; set;}
}