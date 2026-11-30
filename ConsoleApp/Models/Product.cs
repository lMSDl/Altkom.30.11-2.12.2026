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
                return DateTime.Today; //przykład obróbki danych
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
                return $"Id: {Id}, Name: {Name}, Production Date: {GetProductionDate():dd.MM.yyyy}, Expiration Date: {ExpirationDate:dd.MM.yyyy}, Description: {Description}";
            }
        }


        //skrócona wersja gettera: =>
        public string FullInfo2 => $"Id: {Id}, Name: \"{Name}\", {{Production Date: {_productionDate}, Expiration Date: {_expirationDate}}}, Description: {Description}";

    }
}