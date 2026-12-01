
using Microsoft.VisualBasic.FileIO;
using Models;
using Services.InMemory;
using Services.Interfaces;
using System.Runtime.InteropServices;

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
    Console.WriteLine("Id - Name - Price - Created At");
    
    foreach (var item in service.ReadAll())
    {
        Console.WriteLine($"{item.Id} - {item.Name} - {item.Price} - {item.CreatedAt}");
    }

    Console.WriteLine();
    Console.WriteLine("Commands: create, delete, exit");

    string input = Console.ReadLine()!; // ! - operator null-forgiving, mówi kompilatorowi, że nie spodziewamy się tu mimo wszystko nulla

    switch (input.ToLower())
    {
        case "create":
            Create();
            break;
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

void Create()
{
    Product entity = new Product();
    entity.Name = ReadString("Name");
    entity.CreatedAt = ReadDate("Created at");

    service.Create(entity);
}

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

static string ReadString(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine()!;
}

static DateTime ReadDate(string label)
{
    string input = ReadString(label);

    DateTime dateTime;
    try
    {
        dateTime = DateTime.Parse(input);

        if (dateTime > DateTime.Now)
        {
            throw new InvalidDataException("Date cannot be in the future.");
        }

    }
    //filtrujemy wyjątki po typie - możemy obsłużyć różne wyjątki w różny sposób
    //catch z instancją wyjątku (ex) - pozwala na dostęp do informacji o wyjątku
    catch (InvalidDataException ex)
    {
        Console.WriteLine(ex.Message);
        return ReadDate(label);
    }
    //catch tylko z typem wyjątku - nie mamy dostępu do informacji o wyjątku
    catch (FormatException)
    {
        Console.WriteLine($"Invalid date format");
        return ReadDate(label);
    }
    //kolejność catchów - jeśli wyjątek nie pasuje do żadnego z powyższych, to zostanie przechwycony przez ten catch
    //najpierw sprawdzamy bardziej szczegółowe wyjątki, a potem bardziej ogólne
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected {ex.GetType().Name}: {ex.Message}");
        return ReadDate(label);
    }

    return dateTime;
}