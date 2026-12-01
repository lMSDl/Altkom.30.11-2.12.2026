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
    Console.WriteLine("Id - Name - Price - Created At");

    foreach (var item in service.ReadAll())
    {
        Console.WriteLine($"{item.Id} - {item.Name} - {item.Price} - {item.CreatedAt}");
    }

    Console.WriteLine();
    Console.WriteLine("Commands: create, edit, delete, exit");

    string input = Console.ReadLine()!; // ! - operator null-forgiving, mówi kompilatorowi, że nie spodziewamy się tu mimo wszystko nulla

    switch (input.ToLower())
    {
        case "edit":
            Edit();
            break;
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

void Edit()
{
    int id = ReadInt("Id");
    Product? product = service.Read(id);
    if(product is null)
    {
        Console.WriteLine("Id not found.");
        return;
    }

    Product entity = new Product();
    entity.Name = ReadString("Name");
    entity.Price = ReadFloat("Price");
    entity.CreatedAt = ReadDate("Created at");

    service.Update(id, entity);
}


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

    if (!service.Delete(id))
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

static int ReadInt(string label)
{
    Console.Write($"{label}: ");
    string input = Console.ReadLine()!;
    int result;
    //tryParse - próbuje przekonwertować string na int, jeśli się nie uda, to nie rzuca wyjątku, tylko zwraca false
    //rezultat konwersji jest zwracany przez parametr oznaczony jako out
    //out - oznacza, że parametr jest przekazywany przez referencję i może być modyfikowany w funkcji
    bool success = int.TryParse(input, out result);

    if (success)
    {
        return result;
    }

    Console.WriteLine("Invalid number format");
    return ReadInt(label);
}


float ReadFloat(string label)
{
    float result;
    if (TryReadFloat(label, out result))
    {
        return result;
    }
    return ReadFloat(label);
}

//własna implementacja TryPattern - pozwala na obsługę wyjątków w bardziej elegancki sposób
//zgodnie ze wzorcem funkcja zwraca bool, a wynik konwersji jest zwracany przez parametr out
bool TryReadFloat(string label, out float result)
{
    string input = ReadString(label);

    try
    {
        result = float.Parse(input);
        return true;

    }
    catch
    {
        Console.WriteLine($"Invalid number format");
        //result = default;
        result = float.NaN;
        return false;
    }
}