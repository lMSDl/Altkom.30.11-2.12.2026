/*
1. Utwórz przykładowy obiekt
	W Main() stwórz instancję UserProfile wypełnioną danymi (co najmniej jedno zagnieżdżone pole i lista Permissions).

2. Skonfiguruj opcje serializacji
	Użyj var options = new JsonSerializerOptions { WriteIndented = true };
	(Opcjonalnie: PropertyNamingPolicy, DefaultIgnoreCondition, konwertery DateTime itp.)

3. Serializuj obiekt do pliku
	Serializacja: string json = JsonSerializer.Serialize(profile, options);
	Zapis: File.WriteAllText("userProfile.json", json);

4. Załóż przypadki brzegowe przy zapisie
	Obsłuż wyjątki I/O (try/catch), upewnij się, że katalog docelowy istnieje.

5. Wczytaj i zdeserializuj z pliku
	Sprawdź File.Exists("userProfile.json").
	Odczyt: string readJson = File.ReadAllText("userProfile.json");
	Deserializacja: var loaded = JsonSerializer.Deserialize<UserProfile>(readJson, options);

6. Walidacja i obsługa błędów przy wczytywaniu
	Obsłuż sytuacje: plik pusty, niepoprawny JSON (try/catch JsonException), brak wymaganych pól (null checks).
	W razie błędu pokaż komunikat i/lub utwórz obiekt domyślny.

7. Wyświetl dane zdeserializowanego obiektu
	Wypisz na konsolę wczytanego jsona.
*/