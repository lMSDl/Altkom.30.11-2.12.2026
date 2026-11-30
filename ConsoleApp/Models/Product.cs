//namespace - przestrzeń nazw, czyli "adres" pod którym "mieszka" klasa
//namespace zaciągamy używając "using"
namespace ConsoleApp.Models
{

    //klasa Product - klasa, która reprezentuje produkt
    //class - szablon opisujący zachowania i cechy obiektu (instancji klasy), które są tworzone na jej podstawie
    //pełna nazwa klasy to <namespace>.<nazwa>

    //internal - modyfikator dostępu - oznacza, że z klasy można korzystać tylko w obrębie tego samego zestawu (assembly), czyli w tym samym projekcie.
    //  Klasa oznaczona jako internal nie będzie dostępna dla innych projektów, nawet jeśli są one częścią tej samej solucji.
    //  Jest to przydatne, gdy chcemy ukryć implementację klasy przed innymi projektami, ale nadal chcemy mieć możliwość korzystania z niej wewnątrz naszego projektu.
    //public - modyfikator dostępu - oznacza, że z klasy można korzystać z dowolnego miejsca w kodzie, zarówno wewnątrz tego samego projektu, jak i w innych projektach, które odwołują się do tego projektu.
    //  Klasa oznaczona jako public jest dostępna dla wszystkich innych klas i projektów, co pozwala na szerokie udostępnianie jej funkcjonalności.
    //  Jest to przydatne, gdy chcemy, aby klasa była dostępna dla innych części naszego kodu lub dla innych projektów, które mogą korzystać z jej funkcji.
    //brak modyfikatora = najniższy dostępny - w przypadku class to internal
    internal class Product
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


        //pole - zmienna, która przechowuje wartość
        //private - modyfikator dostępu - oznacza, że z pola można korzystać tylko wewnątrz tej samej klasy.
        //  Pole oznaczone jako private nie będzie dostępne dla innych klas, nawet jeśli są one częścią tego samego projektu.
        //  Jest to przydatne, gdy chcemy ukryć implementację pola przed innymi klasami, ale nadal chcemy mieć możliwość korzystania z niego wewnątrz naszej klasy.
        //inne możliwe modyfikatory: public, internal, protected
        //pola zazwyczaj są prywatne ze względu na hermetyzację, a dostęp realizowany jest przez metody getter i setter
        //nazwa pola zaczyna się od podkreślnika, żeby zaznaczyć, że jest to pole prywatne (konwencja c#)
        private DateTime _productionDate;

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

        //Property - właściwości


        //auto-property
        //integruje w sobie pole + metody dostępowe
        public string Name { get; set; }
        //jest możliwoć zmiany modyfikatora dla getter i setter
        public int Id { get; private set; }
        public float Price { get; set; }


        //full-property
        private DateTime _expirationDate; //backing field - pole, które przechowuje wartość właściwości
        public DateTime ExpirationDate
        {
            //getter dla property
            get => _expirationDate; //zapis skrócony dla: get { return _expirationDate; }
            //setter dla property - nie ma jawnego parametru. Wartość, którą chcemy przypisać do property, jest dostępna przez słowo kluczowe value
            set
            {
                _expirationDate = value.Date; //przykład obróbki danych - ustawiamy tylko datę, bez godziny
                //_expirationDate = value;
            }
        }

        //od .net 10 można używać skróconej składni dla full-property, która pozwala na zdefiniowanie property bez konieczności tworzenia osobnego pola.
        //W takim przypadku kompilator automatycznie generuje pole, które jest używane do przechowywania wartości property.
        //Dzięki temu kod staje się bardziej zwięzły i czytelny, zwłaszcza gdy nie potrzebujemy dodatkowej logiki w getterze lub setterze.
        public string Description
        {
            get
            {
                return field;
            }
            set
            {
               // field = value;
               field = value.Trim(); //przykład obróbki danych - usuwamy białe znaki z początku i końca stringa
            }
        }

        //read-only property - property, które ma tylko getter, co oznacza, że jego wartość można ustawić tylko w konstruktorze lub podczas deklaracji
        //albo gdy chcemy generować wartość na podstawie innych pól lub właściwości w runtime.
        public string FullInfo
        {
            get
            {
                //return "Id: " + Id + ", Name: " + Name + ", Production Date: " + _productionDate + ", Expiration Date: " + _expirationDate + ", Description: " + Description;
                //string format = "Id: {0}, Name: {1}, Production Date: {3}, Expiration Date: {2}, Description: {4}";
                //return string.Format(format, Id, Name, _expirationDate, _productionDate, Description);
                //interpolacja stringów - pozwala na wstawianie wartości zmiennych bezpośrednio do stringa, co poprawia czytelność kodu i ułatwia jego pisanie.
                //Aby użyć interpolacji stringów, należy poprzedzić string znakiem '$', a następnie umieścić zmienne wewnątrz nawiasów klamrowych {} w miejscu, gdzie chcemy je wstawić do stringa.
                return $"Id: {Id}, Name: {Name}, Production Date: {GetProductionDate():dd.MM.yyyy}, Expiration Date: {ExpirationDate:dd.MM.yyyy}, Description: {Description}, Price: {Price}";
            }
        }


        //skrócona wersja gettera: =>
        public string FullInfo2 => $"Id: {Id}, Name: \"{Name}\", {{Production Date: {_productionDate}, Expiration Date: {_expirationDate}}}, Description: {Description}";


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