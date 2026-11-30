using ConsoleApp;
using ConsoleApp.Models;

//klasyczny szablon aplikacji konsolowej w C#
/*namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
*/


//nowy szablon aplikacji konsolowej w C#
//instrukcje najwyższego poziomu - top-level statements
//są to instrukcje, które można umieścić bezpośrednio w pliku, bez konieczności definiowania klasy i metody Main.
//Kompilator automatycznie generuje klasę i metodę Main, która jest punktem wejścia do programu.
//Dzięki temu kod staje się bardziej zwięzły i czytelny, zwłaszcza dla prostych programów.
//Wszystko co znajduje się w pliku z top-level statements jest otoczone metodą Main
Console.WriteLine("Hello, World!");

Introduction.Run();

Console.WriteLine(typeof(Product).Name);
Console.WriteLine(typeof(Product).Namespace);
Console.WriteLine(typeof(Product).FullName);

Product p = new Product();
p.SetProductionDate(DateTime.Now);


Console.WriteLine(p.Name);

p.Name = "Komputer";
Console.WriteLine(p.Name);
Console.WriteLine(p.Id);
p.Description = "  Komputer stacjonarny  ";

//p.Id = 10; //błąd kompilacji - setter jest prywatny, więc nie można ustawić wartości Id z poziomu kodu zewnętrznego
Console.WriteLine(p.FullInfo);

Product p2 = new Product();
Product p3 = new Product("Laptop");
Product p4 = new Product("Mleko", DateTime.Now.AddDays(10));

Console.WriteLine(p2.FullInfo);
Console.WriteLine(p3.FullInfo);
Console.WriteLine(p4.FullInfo);