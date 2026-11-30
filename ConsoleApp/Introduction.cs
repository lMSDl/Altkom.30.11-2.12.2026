using ConsoleApp.Models;

namespace ConsoleApp
{
    //klasa statyczna - klasa, która nie może zostać zainicjalizowana, czyli nie można tworzyć obiektów tej klasy.
    //Wszystkie członkowie klasy statycznej muszą być również statyczni (metody, pola, właściwości itp.).
    //Klasy statyczne są często używane do grupowania metod pomocniczych lub funkcji, które nie wymagają stanu (danych instancji) i mogą być wywoływane bez konieczności tworzenia obiektu.
    //Aby zdefiniować klasę statyczną, należy użyć słowa kluczowego static przed deklaracją klasy (np. public static class ClassName).
    internal static class Introduction
    {
        //metoda statyczna - metoda, która może być wywołana bez tworzania instancji klasy.
        //Metody statyczne są związane z klasą, a nie z konkretnym obiektem, co oznacza, że można je wywołać bez konieczności tworzenia obiektu tej klasy.
        //Metody statyczne są często używane do definiowania funkcji pomocniczych lub operacji, które nie wymagają dostępu do danych instancji klasy.
        //Aby wywołać metodę statyczną, należy użyć nazwy klasy, a następnie operatora kropki i nazwy metody (np. ClassName.MethodName()).
        //Metoda statyczna może występować w klasie niestatycznej.
        public static void Run()
        {

            //Nullable - typy wartościowe, które mogą przyjmować wartość null.
            //Tworzy w pamięci parę: wartość i flagę, która informuje czy wartość jest ustawiona.
            //Wartość null oznacza brak wartości. Nullable jest przydatny w sytuacjach, gdy chcemy reprezentować brak wartości dla typów wartościowych, takich jak int, double, bool itp.
            //W C# można użyć Nullable<T> lub skróconej wersji T?, gdzie T jest typem wartościowym.
            int a = 5;
            Nullable<int> b = null;
            int? c = null;

            ChangeInt(a);
            Console.WriteLine(a);


            Product product1 = new Product
            {
                //Id = 1,
                Name = "Laptop"
            };

            Product? product2 = null;

            ChangeProduct(product1);
            Console.WriteLine(product1.Name);

            ChangeProduct(product2);


            void ChangeProduct(Product? product)
            {
                if (product == null)
                    return;
                product.Name = "Komputer";
            }

            void ChangeInt(int number)
            {
                number = 10;
            }
        }
    }
}
