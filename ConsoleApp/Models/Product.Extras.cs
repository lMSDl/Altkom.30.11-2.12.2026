
namespace ConsoleApp.Models
{

    internal partial class Product
    {
        //przeciążenie operatora + - pozwala na dodawanie dwóch obiektów klasy Product - w tym przypadku robiony jest zestaw z 2 produków
        //przeciążenie wymaga zdefiniowania metody statycznej, która przyjmuje dwa parametry (lewa i prawa strona operatora) oraz słowa kluczowego "operator"
        //możemy przeciążać operatory, które są zdefiniowane w C# (np. +, -, *, /, ==, !=, <, >, <=, >=)
        public static Product operator +(Product left, Product right)
        {
            return new Product
            {
                Name = left.Name + " + " + right.Name,
                ExpirationDate = left.ExpirationDate < right.ExpirationDate ? left.ExpirationDate : right.ExpirationDate,
                Description = left.Description + " + " + right.Description,
                Price = (left.Price + right.Price) * 0.9f
            };
        }

        //możemy przeciążać operator + dla różnych typów, np. Product i float, co pozwala na dodawanie ceny do produktu
        public static Product operator +(Product product, float price)
        {
            product.Price += price;
            return product;
        }

        public static Product operator +(float price, Product product)
        {
            return product + price;
        }

        public static Product operator -(Product product, float price)
        {
            product.Price -= price;
            return product;
        }

        public static Product operator *(Product product, float multiplier)
        {
            product.Price *= multiplier;
            return product;
        }
    }
}