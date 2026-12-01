
using Microsoft.VisualBasic.FileIO;
using Models;
using Services.InMemory;
using Services.Interfaces;

IProductsService service = new ProductsService();

service.Create(new Product { Name = "Product 1", Price = 10.99f });

Product product = new Product();
product.Name = "Product 2";
product.Price = 20.99f;
service.Create(product);

bool exit = false;
do
{
    Console.Clear();
    Console.WriteLine("Id - Name - Price");
    
    foreach (var item in service.ReadAll())
    {
        Console.WriteLine($"{item.Id} - {item.Name} - {item.Price}");
    }

    Console.WriteLine();
    Console.WriteLine("Commands: delete, exit");

    string input = Console.ReadLine()!; // ! - operator null-forgiving, mówi kompilatorowi, że nie spodziewamy się tu mimo wszystko nulla

    switch (input.ToLower())
    {
        case "delete":
            Delete();
            break;
        case "exit":
            exit = true;
            Console.WriteLine("Exiting the application...");
            break;
        default:
            Console.WriteLine("Unknown command.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();

} while (!exit);

void Delete()
{
    Console.Write("Id: ");
    string input = Console.ReadLine()!;
    int id;

    //try-catch - służy do obsługi wyjątków
    //w bloku try umieszczamy kod, który może rzucić wyjątek
    try
    {
        id = int.Parse(input);
    }
    //catch (bez parametrów) - przechwytujemy wszystkie wyjątki i nie dostajemy informacji jaki to wyjątek
    catch
    {
        id = -1;
    }
    
    if(!service.Delete(id))
    {
        Console.WriteLine("Id not found.");
    }
}