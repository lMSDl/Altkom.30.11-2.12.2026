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
            employees.Where(x => x.Department == "IT")
                .OrderBy(x => x.Name)
                .Select(x => x.Name.Split()[0])
                .ToList()
                .ForEach(name => Console.WriteLine(name));
            // 2. Pobierz pracowników starszych niż 30 lat, którzy zarabiają powyżej 7000, posortowanych malejąco po pensji.
            employees.Where(x => x.Age > 30)
                .Where(x => x.Salary > 7000)
                .OrderByDescending(x => x.Salary)
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Age: {e.Age}, Salary: {e.Salary}"));
            // 3. Zwróć pięciu najlepiej zarabiających pracowników z działów IT lub Sales. Zwróć tylko pola Name, Department i Salary.
            employees.Where(x => x.Department == "IT" || x.Department == "Sales")
                .OrderByDescending(x => x.Salary)
                .Take(5)
                .Select(x => new { x.Name, x.Department, x.Salary })
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary}"));
            // 4. Pobierz pracowników, których imię zaczyna się na literę A lub M, posortowanych rosnąco po Age.
            employees.Where(x => x.Name.StartsWith("A") || x.Name.StartsWith("M"))
                .OrderBy(x => x.Age)
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Age: {e.Age}"));
            // 5. Pobierz pracowników młodszych niż 35 lat, których pensja jest większa niż średnia pensja wszystkich pracowników. Posortuj ich malejąco po Salary.
            var averageSalary = employees.Average(x => x.Salary);
            employees.Where(x => x.Age < 35)
                .Where(x => x.Salary > averageSalary)
                .OrderByDescending(x => x.Salary)
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Age: {e.Age}, Salary: {e.Salary}"));
            // 6. Pogrupuj pracowników według Department. Dla każdego działu zwróć nazwę działu oraz liczbę zatrudnionych pracowników.
            employees.GroupBy(x => x.Department)
                .Select(x => new { x.Key, count = x.Count() })
                .ToList()
                .ForEach(d => Console.WriteLine($"Department: {d.Key}, Count: {d.count}"));
            // 7. Dla każdego działu oblicz średnią pensję pracowników. Zwróć nazwę działu i średnią pensję. Posortuj wyniki malejąco po średniej pensji.
            employees.GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    AverageSalary = g.Average(e => e.Salary)
                })
                .OrderByDescending(d => d.AverageSalary)
                .ToList()
                .ForEach(d => Console.WriteLine($"Department: {d.Department}, Average Salary: {d.AverageSalary}"));
            // 8. Pobierz najstarszego pracownika z każdego działu. Zwróć tylko pola Name, Department i Age.
            employees.GroupBy(e => e.Department)
                .Select(g => g.OrderByDescending(e => e.Age).First())
                .Select(e => new { e.Name, e.Department, e.Age })
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Department: {e.Department}, Age: {e.Age}"));
            // 9. Znajdź pracowników, którzy zarabiają więcej niż średnia pensja w ich dziale. Zwróć Name, Department i Salary, a wyniki posortuj malejąco po Salary.
            employees.GroupBy(e => e.Department)
                .SelectMany(g => g.Where(e => e.Salary > g.Average(emp => emp.Salary))) //SelectMany - spłaszcza kolekcję, czyli zamienia kolekcję kolekcji na jedną kolekcję
                .OrderByDescending(e => e.Salary)
                .Select(e => new { e.Name, e.Department, e.Salary })
                .ToList()
                .ForEach(e => Console.WriteLine($"Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary}"));
            // 10. Pogrupuj pracowników według Department i dla każdego działu zwróć nazwę działu, liczbę pracowników, średnią pensję oraz najwyższą i najniższą pensję. Wyświetl tylko te działy, w których średnia pensja przekracza 7000. Posortuj wyniki malejąco po średniej pensji.
            employees.GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AverageSalary = g.Average(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary)
                })
                .Where(d => d.AverageSalary > 7000)
                .OrderByDescending(d => d.AverageSalary)
                .ToList()
                .ForEach(d => Console.WriteLine($"Department: {d.Department}, Count: {d.Count}, Average Salary: {d.AverageSalary}, Max Salary: {d.MaxSalary}, Min Salary: {d.MinSalary}"));
        }
    }
}
