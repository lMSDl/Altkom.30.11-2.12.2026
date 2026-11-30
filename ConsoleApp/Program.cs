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

//inicjalizator obiektów - pozwala na przypisanie wartości do właściwości obiektu w momencie jego tworzenia, bez konieczności wywoływania konstruktora z parametrami.
//Inicjalizator obiektów jest szczególnie przydatny, gdy chcemy szybko utworzyć obiekt i przypisać mu wartości właściwości, co poprawia czytelność kodu i zmniejsza ilość kodu potrzebnego do inicjalizacji obiektu.
//Inicjalizator obiektów ""uruchamiamy" za pomocą nawiasów klamrowych {} po wywołaniu konstruktora.
Product p5 = new Product() { Description = "  BIO", Name = "Mleko", ExpirationDate = DateTime.Now.AddDays(10) };
Product p6 = new Product("Mleko", DateTime.Now.AddDays(10))
{
    Description = "UHT"
};

Console.WriteLine(p5.FullInfo);
Console.WriteLine(p6.FullInfo);

Console.WriteLine("----");

Console.WriteLine(1 + 1); //2
Console.WriteLine("1" + 1); //"11" - operator + jest przeciążony dla stringów, więc jeśli jeden z operandów jest stringiem, drugi operand zostanie przekonwertowany na string i zostanie wykonane konkatenowanie (łączenie) stringów.
Console.WriteLine(1 + "1"); //"11"
Console.WriteLine("1" + 1 + 1); // "111" - operator + jest wykonywany od lewej do prawej, więc najpierw zostanie wykonane "1" + 1, co daje "11", a następnie "11" + 1, co daje "111".
Console.WriteLine(1 + 1 + "1"); // "21" - operator + jest wykonywany od lewej do prawej, więc najpierw zostanie wykonane 1 + 1, co daje 2, a następnie 2 + "1", co daje "21".


Product mouse = new Product("Mysz", DateTime.Now.AddDays(365))
{
    Description = "Mysz komputerowa",
    Price = 50.0f
};
Product keyboard = new Product("Klawiatura", DateTime.Now.AddDays(365))
{
    Description = "Klawiatura komputerowa",
    Price = 100.0f
};

Product bundle = mouse + keyboard;

Console.WriteLine(bundle.FullInfo);

bundle = bundle + 15;
Console.WriteLine(bundle.FullInfo);

bundle = 15 + bundle;
Console.WriteLine(bundle.FullInfo);

bundle =     bundle * 0.5f;
Console.WriteLine(bundle.FullInfo);
