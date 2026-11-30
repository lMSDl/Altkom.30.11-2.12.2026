
namespace ConsoleApp.Models
{

    internal partial class Product
    {
        //metoda konstrukcyjna (konstruktor) - bezparametrowy
        //konstruktor ustawia wszystkie pola na wartości domyślne (null dla typów referencyjnych, 0 dla typów numerycznych, false dla bool itp.) lub wartości wskazane przez programistę
        //konstuktory głównie wykorzystywane są w celu wstępnej konfiguracji obiektu
        //budowa: <modyfikator dostępu> <nazwa klasy>(<opcjonalne parametry>)
        //jeśli klasa nie ma żadnego konstruktora, kompilator automatycznie generuje konstruktor bezparametrowy, który ustawia wszystkie pola i właściwości na wartości domyślne.
        //Jeśli klasa ma zdefiniowany konstruktor, kompilator nie generuje już konstruktora bezparametrowego, więc jeśli chcemy mieć możliwość tworzenia obiektów bez podawania argumentów, musimy jawnie zdefiniować konstruktor bezparametrowy.
        public Product()
        {
            _productionDate = DateTime.Now; //ustawienie wartości domyślnej dla pola _productionDate
        }

        //konstruktor parametrowy - pozwala na ustawienie wartości pól podczas tworzenia obiektu, co może być wygodne i czytelne, zwłaszcza gdy klasa ma wiele pól, które muszą być zainicjalizowane.
        //Konstruktor parametrowy umożliwia przekazanie wartości bezpośrednio do konstruktora, co może poprawić czytelność kodu i ułatwić tworzenie obiektów z określonymi wartościami.
        //przeciążenie metody konstrukcyjnej - możliwość zdefiniowania wielu konstruktorów, ale różniących się listą parametrów. Dzięki temu można tworzyć obiekty na różne sposoby, w zależności od potrzeb, co zwiększa elastyczność i użyteczność klasy.
        //: this() - odwołanie się do innego konstruktora tej samej klasy. W tym przypadku, konstruktor parametrowy wywołuje konstruktor bezparametrowy, co pozwala na wykonanie wspólnej logiki inicjalizacji (ustawienie daty produkcji) przed ustawieniem wartości pola Name.
        //  Dzięki temu można uniknąć duplikowania kodu i zapewnić spójność inicjalizacji obiektów. Tak zwany konstruktor teleskopowy
        public Product(string name) : this() //wywołanie konstruktora bezparametrowego, który ustawia wartość pola _productionDate na DateTime.Now
        {
            Name = name.ToUpper();
        }

        //jeśli w klasie występuje jakiś konstruktor parametrowy, to konstuktor bezparametrowy nie zostanie automatycznie wygenerowany
        //jeśli chcemy mieć dalej możliwość tworzenia obiektów bez podawania argumentów, musimy jawnie zdefiniować konstruktor bezparametrowy
        public Product(string name, DateTime expirationDate) : this(name)
        {
            ExpirationDate = expirationDate;
        }

        //getter - do pobierania wartości - metoda zwraca wartość pola lub "przetwarza" ją przed zwróceniem
        //budowa metody: <modyfikator dostępu> <typ zwracany> Get<nazwa_pola>()
        internal DateTime GetProductionDate()
        {
            if(_productionDate == default) //default - wartość domyślna dla typu wartościowego (value type) - dla DateTime jest to 01.01.0001 00:00:00
            {
                //obsługa przypadku, gdy data produkcji nie została ustawiona
                return DateTime.Today.AddDays(-10); //przykład obróbki danych
            }
            //return - słowo kluczowe, które zwraca wartość z metody i kończy jej wykonywanie
            return _productionDate;
        }

        //setter - do ustawiania wartości - metoda przyjmuje parametr, który możemy przypisać do pola lub "obrobić"
        //void - metoda nic nie zwraca
        //budowa metody: <modyfikator dostępu> void Set<nazwa_pola>(<parametry>)
        public void SetProductionDate(DateTime productionDate)
        {
            //this.productionDate = productionDate.Date;
            _productionDate = productionDate.Date;
        }
    }
}