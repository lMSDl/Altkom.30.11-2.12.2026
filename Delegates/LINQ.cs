namespace Delegates
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal Salary { get; set; }
    }

    internal class LINQ
    {
        private readonly List<Employee> employees =
        [
            new Employee { Id = 1, Name = "Anna Nowak", Department = "HR", Age = 34, Salary = 6200 },
            new Employee { Id = 2, Name = "Tomasz Kowalski", Department = "IT", Age = 28, Salary = 8700 },
            new Employee { Id = 3, Name = "Marta Wiśniewska", Department = "IT", Age = 41, Salary = 9100 },
            new Employee { Id = 4, Name = "Paweł Zieliński", Department = "Sales", Age = 38, Salary = 6700 },
            new Employee { Id = 5, Name = "Katarzyna Krawczyk", Department = "Sales", Age = 25, Salary = 5100 },
            new Employee { Id = 6, Name = "Jan Maj", Department = "HR", Age = 31, Salary = 6000 },
            new Employee { Id = 7, Name = "Ewa Tomaszewska", Department = "Marketing", Age = 29, Salary = 5800 }
        ];

        public void Exercises()
        {

            // 1. Pobierz imiona pracowników z działu IT, posortowane alfabetycznie.

            // 2. Pobierz pracowników starszych niż 30 lat, którzy zarabiają powyżej 7000, posortowanych malejąco po pensji.

            // 3. Zwróć pięciu najlepiej zarabiających pracowników z działów IT lub Finance. Zwróć tylko pola Name, Department i Salary.

            // 4. Pobierz pracowników, których imię zaczyna się na literę A lub M, posortowanych rosnąco po Age.

            // 5. Pobierz pracowników młodszych niż 35 lat, których pensja jest większa niż średnia pensja wszystkich pracowników. Posortuj ich malejąco po Salary.

            // 6. Pogrupuj pracowników według Department. Dla każdego działu zwróć nazwę działu oraz liczbę zatrudnionych pracowników.

            // 7. Dla każdego działu oblicz średnią pensję pracowników. Zwróć nazwę działu i średnią pensję. Posortuj wyniki malejąco po średniej pensji.

            // 8. Pobierz najstarszego pracownika z każdego działu. Zwróć tylko pola Name, Department i Age.

            // 9. Znajdź pracowników, którzy zarabiają więcej niż średnia pensja w ich dziale. Zwróć Name, Department i Salary, a wyniki posortuj malejąco po Salary.

            // 10. Pogrupuj pracowników według Department i dla każdego działu zwróć nazwę działu, liczbę pracowników, średnią pensję oraz najwyższą i najniższą pensję. Wyświetl tylko te działy, w których średnia pensja przekracza 7000. Posortuj wyniki malejąco po średniej pensji.

        }
    }
}
