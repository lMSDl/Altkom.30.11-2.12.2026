using Models;
using Services.InMemory;
using Services.Interfaces;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace ItemsManager
{
    // <T> - parametr generyczny, który pozwala na tworzenie klas, metod i interfejsów, które mogą działać z różnymi typami danych.
    //      Dzięki temu możemy tworzyć bardziej elastyczne i wielokrotnego użytku komponenty, które mogą być używane z różnymi typami danych bez konieczności duplikowania kodu.
    // where T : - ograniczenie generyczne, które określa, że typ T musi dziedziczyć po klasie Entity.
    //      Oznacza to, że możemy używać tylko tych typów danych, które są klasami dziedziczącymi po Entity, co pozwala na korzystanie z właściwości i metod zdefiniowanych w klasie Entity w naszej klasie EntityManager.
    internal abstract class EntityManager<T> where T : Entity, new()
    {
        protected IEntitiesService<T> _service = new EntitiesService<T>();
        private string? _filePath;

        public EntityManager(string? filePath)
        {
            _filePath = filePath;
        }

        public virtual void Run()
        {
            bool exit = false;
            do
            {
                Console.Clear();
                Console.WriteLine(GetHeader());

                foreach (T item in _service.ReadAll())
                {
                    Console.WriteLine(item.ToString());
                }

                Console.WriteLine();
                Console.WriteLine("Commands: create, edit, delete, json, xml, import, exit");

                string input = Console.ReadLine()!; // ! - operator null-forgiving, mówi kompilatorowi, że nie spodziewamy się tu mimo wszystko nulla

                switch (input.ToLower())
                {
                    case "import":
                        Import();
                        break;
                    case "json":
                        ToJson();
                        break;
                    case "xml":
                        ToXml();
                        break;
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
                _ = Console.ReadKey();

            } while (!exit);
        }

        private void Import()
        {
            string filePath = ReadString("Enter file path to import data from");
            filePath = filePath.Trim('"');
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found.");
                return; //jeśli plik nie istnieje, to wychodzimy z metody
            }

            IEnumerable<T>? items = null;

            switch (Path.GetExtension(filePath).ToLower()) //Path - fasada do operacji na ścieżkach plików, GetExtension - zwraca rozszerzenie pliku z podanej ścieżki
            {
                case ".json":
                    string data = File.ReadAllText(filePath); //odczytujemy cały plik do stringa
                    items = JsonSerializer.Deserialize<IEnumerable<T>>(data, _jsonOptions);
                    break;

                case ".xml":
                    {
                        XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>)); //tworzymy serializer XML dla listy typu T
                        using FileStream fileStream = new FileStream(filePath, FileMode.Open); //otwieramy plik do odczytu
                        items = (List<T>?)xmlSerializer.Deserialize(fileStream); //deserializujemy dane XML do listy typu T
                    }
                    break;
                default:
                    Console.WriteLine("Unsupported file format.");
                    return; //jeśli format pliku nie jest obsługiwany, to wychodzimy z metody
            }

            foreach (var item in items)
            {
                _service.Create(item); //dodajemy każdy element do serwisu
            }
        }

        //serializacja - proces przekształcania obiektu w format, który można przechowywać lub przesyłać
        private void ToXml()
        {
            IEnumerable<T> items = _service.ReadAll();
            XmlSerializer xmlSerializer = new(items.GetType());

            MemoryStream memoryStream = new(); // strumień pamięci do przechowywania danych XML
            xmlSerializer.Serialize(memoryStream, items);

            var xmlArray = memoryStream.ToArray(); //konwertujemy strumień pamięci na tablicę bajtów
            var xml = System.Text.Encoding.Default.GetString(xmlArray); //konwertujemy tablicę bajtów na string
            Console.WriteLine(xml);

            SaveToFile(xml, "xml");
        }

        //Newtonsoft.Json - popularna biblioteka do serializacji i deserializacji JSON w C#
        //xml w Newtonsoft.Json jest budowany z JSON-a, dlatego najpierw konwertujemy obiekt na JSON, a potem na XML
        /*private void ToXml()
        {
            var json = ToJson(); //wywołujemy metodę ToJson, aby uzyskać dane w formacie JSON

            // XmlNodeConverter wymaga obiektu JSON na poziomie głównym. ToJson zwraca tablicę,
            // dlatego umieszczamy ją pod nazwanym polem przed konwersją na XML.
            var rootObject = new JObject
            {
                ["items"] = JArray.Parse(json)
            };

            JsonConvert.DeserializeXNode(rootObject.ToString(Formatting.Indented), "Root")
                .Save(Console.Out); //zapisujemy wynikowy XML do konsoli
        }*/

        JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true, // Ustawienie WriteIndented na true powoduje, że wynikowy JSON będzie sformatowany z wcięciami i nowymi liniami, co ułatwia jego czytanie.
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // PropertyNamingPolicy - pozwala na określenie sposobu nazewnictwa właściwości w JSON-ie. W tym przypadku używamy CamelCase, czyli pierwsza litera mała, a kolejne słowa zaczynają się od wielkiej litery
            IgnoreReadOnlyProperties = true, // IgnoreReadOnlyProperties - pozwala na pominięcie właściwości tylko do odczytu podczas serializacji, co może być przydatne, jeśli chcemy uniknąć niepotrzebnych danych w JSON-ie
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault, // DefaultIgnoreCondition - pozwala na określenie warunku, kiedy właściwości mają być pomijane podczas serializacji. W tym przypadku pomijamy właściwości, które mają wartość domyślną (np. null dla referencji, 0 dla liczb, false dla bool)
        };


        private void ToJson()
        {
            IEnumerable<T> items = _service.ReadAll();

            
            //JsonSerializer - klasa do serializacji obiektów do formatu JSON
            //JsonSerializer może serializować obiekty bezpośrednio do stringa
            string json = System.Text.Json.JsonSerializer.Serialize(items, _jsonOptions);
            Console.WriteLine(json);
            SaveToFile(json, "json");
        }

        //Newtonsoft.Json - popularna biblioteka do serializacji i deserializacji JSON w C#
        /*private string ToJson()
        {
            var items = _service.ReadAll();

            JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(), // Ustawienie ContractResolver na CamelCasePropertyNamesContractResolver powoduje, że nazwy właściwości w JSON-ie będą w formacie camelCase, co jest popularnym stylem nazewnictwa w JavaScript i JSON.
                DefaultValueHandling = DefaultValueHandling.Ignore, // Ustawienie DefaultValueHandling na Ignore powoduje, że właściwości z wartościami domyślnymi (np. null dla referencji, 0 dla liczb, false dla bool) będą pomijane podczas serializacji, co może zmniejszyć rozmiar wynikowego JSON-a i uczynić go bardziej czytelnym.
                DateFormatHandling = DateFormatHandling.IsoDateFormat, // Ustawienie DateFormatHandling na IsoDateFormat powoduje, że daty będą serializowane w formacie ISO 8601, który jest standardem międzynarodowym i jest szeroko stosowany w aplikacjach webowych i API.
            };

            //string json = JsonConvert.SerializeObject(items, Formatting.Indented); // Formatting.Indented - pozwala na sformatowanie wynikowego JSON-a z wcięciami i nowymi liniami, co ułatwia jego czytanie
            string json = JsonConvert.SerializeObject(items, jsonSerializerSettings);
            Console.WriteLine(json);
            return json;
        }*/

        void SaveToFile(string data, string extension)
        {
            Console.WriteLine("Save to file? (y/n)");
            string? input = Console.ReadLine();
            if (input?.ToLower() != "y")
            {
                return;
            }

            //File - fasada z najpopularniejszymi / najbardziej przydatnymi operacjami na plikach
            File.WriteAllText($"{_filePath}{Path.PathSeparator}data.{extension}", data);
        }

        void SaveToFileUsingStreams(string data, string extension)
        {
            Console.WriteLine("Save to file? (y/n)");
            string? input = Console.ReadLine();
            if (input?.ToLower() != "y")
            {
                return; //jeśli użytkownik nie chce zapisać do pliku, to wychodzimy z metody
            }

            //klasy strumieniowe - klasy opierające swoje działanie na strumieniu byte'ów
            //wykorzystanie using spowoduje automatyczne wywołanie funkcji Dispose
            using FileStream fileStream = new FileStream($"{_filePath}\\data.{extension}", FileMode.Create); //FileMode.Create - tworzy nowy plik lub nadpisuje istniejący

            /*var bytes = Encoding.Default.GetBytes(data);
            fileStream.Write(bytes);*/

            //klasa pomocnicza do zapisu danych do strumienia obsługująca różne obiekty (w tym string)
            using StreamWriter streamWriter = new StreamWriter(fileStream); //tworzymy strumień zapisu do pliku
            streamWriter.Write(data); //zapisujemy dane do pliku


            fileStream.Flush(); //wypychamy dane z bufora do pliku

            //fileStream.Close(); //Close() - zamyka strumień i zwalnia zasoby używane przez strumień, w tym przypadku zamyka plik i zwalnia pamięć
            //fileStream.Dispose(); //Dispose() - zwalnia zasoby używane przez strumień, w tym przypadku zamyka plik i zwalnia pamięć
        }

        protected virtual string GetHeader()
        {
            return "Id - Name";
        }

        private void Edit()
        {
            int id = ReadInt("Id");
            T? current = _service.Read(id);
            if (current is null)
            {
                Console.WriteLine("Id not found.");
                return;
            }

            T entity = new()
            {
                Name = ReadString($"Name ({current.Name})", current.Name)
            };

            //entity.Price = ReadFloat($"Price ({serviceEntity.Price})", serviceEntity.Price);
            //entity.CreatedAt = ReadDate($"Created at ({serviceEntity.CreatedAt})", serviceEntity.CreatedAt);
            ExtraEdit(current, entity);

            _ = _service.Update(id, entity);
        }
        protected abstract void ExtraEdit(T current, T edited);


        private void Create()
        {
            T entity = new()
            {
                Name = ReadString("Name")
            };
            //entity.Price = ReadFloat("Price");
            //entity.CreatedAt = ReadDate("Created at");
            ExtraCreate(entity);

            _service.Create(entity);
        }

        protected abstract void ExtraCreate(T entity);

        private void Delete()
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

            if (!_service.Delete(id))
            {
                Console.WriteLine("Id not found.");
            }
        }


        //alternatywą do parametru opcjonalnego jest przeciążenie metody - tworzymy kilka metod o tej samej nazwie, ale z różnymi parametrami
        //jednak ze względu na instrukcje najwyższego poziomu nie możemy w tym pliku przeciążać metod
        /*string ReadString(string label)
        {
            Console.Write($"{label}: ");
            return Console.ReadLine()!;
        }*/

        //@ - pozwala używać słów kluczowych jako nazw zmiennych, parametrów itp. - przydatne gdy chcemy zachować czytelność kodu i użyć słowa kluczowego jako nazwy
        //parametr opcjonalny - pozwala na pominięcie argumentu przy wywołaniu funkcji, jeśli nie chcemy go podawać. Musimy podać wartość domyślną dla parametru opcjonalnego.
        //W tym przypadku, jeśli nie podamy wartości dla parametru @default, to zostanie użyta wartość domyślna "" (pusty string)
        private static string ReadString(string label, string @default = "")
        {
            Console.Write($"{label}: ");
            string input = Console.ReadLine()!;

            return string.IsNullOrWhiteSpace(input) ? @default : input;
        }

        protected DateTime ReadDate(string label, DateTime? @default = null)
        {
            // @default?.ToString() - jeśli @default jest null, to nie wywołujemy metody ToString(), tylko zwracamy null
            // ?? - jeśli wynik wyrażenia po lewej stronie jest null,to zwracamy to co jest po prawej stronie operatora ??
            string input = ReadString(label, @default?.ToString() ?? "");

            /*if(@default is not null)
            {
                input = @default.ToString();
            }
            else
            {
                input = "";
            }*/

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

        public static int ReadInt(string label, int @default = 0)
        {
            string input = ReadString(label, @default.ToString());
            //tryParse - próbuje przekonwertować string na int, jeśli się nie uda, to nie rzuca wyjątku, tylko zwraca false
            //rezultat konwersji jest zwracany przez parametr oznaczony jako out
            //out - oznacza, że parametr jest przekazywany przez referencję i może być modyfikowany w funkcji
            bool success = int.TryParse(input, out int result);

            if (success)
            {
                return result;
            }

            Console.WriteLine("Invalid number format");
            return ReadInt(label);
        }


        protected float ReadFloat(string label, float @default = 0)
        {
            string input = ReadString(label, @default.ToString());
            return TryReadFloat(input, out float result) ? result : ReadFloat(label, @default);
        }

        //własna implementacja TryPattern - pozwala na obsługę wyjątków w bardziej elegancki sposób
        //zgodnie ze wzorcem funkcja zwraca bool, a wynik konwersji jest zwracany przez parametr out
        private bool TryReadFloat(string input, out float result)
        {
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
    }
}

