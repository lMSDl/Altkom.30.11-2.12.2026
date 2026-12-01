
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
    Console.WriteLine("Commands: exit");

    string input = Console.ReadLine()!; // ! - operator null-forgiving, mówi kompilatorowi, że nie spodziewamy się tu mimo wszystko nulla

    switch (input.ToLower())
    {
        case "exit":
            exit = true;
            Console.WriteLine("Exiting the application...");
            break;
        default:
            Console.WriteLine("Unknown command.");
            break;
    }

    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();

} while (!exit);