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


        public string Name { get; set; }
        public int Id { get; set; }
    }
}