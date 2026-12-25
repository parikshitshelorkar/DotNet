using CatalogApiMvc.Controllers;
using CatalogApiMvc.Models;
using CatalogApiMvc.Repository;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();

internal static class Program
{
    private static void Main()
    {
//  Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")?? 
        var connectionString = "Server=localhost;Port=3306;Database=productsdb;User=parikshit;Password=mintOs123;";
        var userController = new UserController(connectionString);
        userController.Initialize();

        // var uiManager = new UIManager(userController);
        // uiManager.Run();
    }
}