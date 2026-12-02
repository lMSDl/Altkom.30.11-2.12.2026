public static class AsyncExamples
{
    private static readonly HttpClient Http = new();

    // 1. Task bez wyniku.
    public static async Task RunTaskWithoutResultAsync()
    {
        Console.WriteLine("\n--- Task bez wyniku ---");

        Task task = Task.Run(() =>
        {
            Console.WriteLine("Zadanie rozpoczęło działanie");

            long sum = 0;
            for (int i = 0; i < 10_000_000; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Zadanie zakończyło działanie. Suma: {sum}");
        });

        Console.WriteLine("Metoda może wykonywać dalszy kod podczas pracy zadania");
        await task;
        Console.WriteLine("Zakończono oczekiwanie na zadanie");
    }

    // 2. Task zwracający wynik.
    public static async Task RunTaskWithResultAsync()
    {
        Console.WriteLine("\n--- Task z wynikiem ---");

        Task<int> task = Task.Run(() =>
        {
            int a = 10;
            int b = 20;
            return a + b;
        });

        int result = await task;
        Console.WriteLine($"Wynik zadania: {result}");
    }

    // 3. Kilka zadań jednocześnie.
    public static async Task RunSeveralTasksAsync()
    {
        Console.WriteLine("\n--- Kilka zadań jednocześnie ---");

        Task task1 = Task.Delay(2000);
        Task task2 = Task.Delay(3000);
        Task task3 = Task.Delay(1000);

        Console.WriteLine("Uruchomiono wszystkie zadania");
        await Task.WhenAll(task1, task2, task3);
        Console.WriteLine("Wszystkie zadania zostały zakończone");
    }

    // 4. Pobieranie jednego wyniku.
    public static async Task GetResultAsync()
    {
        Console.WriteLine("\n--- Pobieranie wyniku zadania ---");

        Task<int> task = CalculateAsync();
        Console.WriteLine("Oczekiwanie na wynik");

        int result = await task;
        Console.WriteLine($"Otrzymany wynik: {result}");
    }

    public static async Task<int> CalculateAsync()
    {
        await Task.Delay(2000);
        return 100;
    }

    // 5. Pobieranie wyników wielu zadań.
    public static async Task GetMultipleResultsAsync()
    {
        Console.WriteLine("\n--- Pobieranie wielu wyników ---");

        Task<int> task1 = CalculateNumberAsync(30);
        Task<int> task2 = CalculateNumberAsync(20);
        Task<int> task3 = CalculateNumberAsync(10);

        int[] results = await Task.WhenAll(task1, task2, task3);

        foreach (int result in results)
        {
            Console.WriteLine($"Wynik: {result}");
        }
    }

    private static async Task<int> CalculateNumberAsync(int number)
    {
        await Task.Delay(100 * number);
        return number * 2;
    }

    // 6. Obsługa wyjątków.
    public static async Task HandleExceptionAsync()
    {
        Console.WriteLine("\n--- Obsługa wyjątków ---");

        try
        {
            Task<int> task = CalculateWithErrorAsync();
            int result = await task;
            Console.WriteLine($"Wynik: {result}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Błąd operacji: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Inny błąd: {ex.Message}");
        }
    }

    private static async Task<int> CalculateWithErrorAsync()
    {
        await Task.Delay(1000);
        throw new InvalidOperationException("Nie można wykonać obliczenia.");
    }

    // 7. Anulowanie za pomocą tokenu.
    public static async Task CancelWithTokenAsync()
    {
        Console.WriteLine("\n--- Anulowanie zadania ---");

        using CancellationTokenSource cts = new CancellationTokenSource();
        Task task = PerformWorkAsync(cts.Token);

        await Task.Delay(2200);
        Console.WriteLine("Wysyłanie żądania anulowania");
        cts.Cancel();

        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Zadanie zostało anulowane");
        }
    }

    private static async Task PerformWorkAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            /*if (token.IsCancellationRequested)
                return;*/
            Console.WriteLine($"Wykonywanie kroku: {i}");
            await Task.Delay(1000, token);
        }
    }

    // 8. Automatyczne anulowanie po określonym czasie.
    public static async Task CancelAfterAsync()
    {
        Console.WriteLine("\n--- Automatyczne anulowanie ---");

        using CancellationTokenSource cts = new();
        cts.CancelAfter(TimeSpan.FromSeconds(3));

        try
        {
            await PerformWorkAsync(cts.Token);
            Console.WriteLine("Operacja zakończona poprawnie");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operacja została anulowana");
        }
    }

    // 9. Anulowanie obliczeń CPU.
    public static async Task CancelCpuWorkAsync()
    {
        Console.WriteLine("\n--- Anulowanie obliczeń CPU ---");

        using CancellationTokenSource cts = new();
        cts.CancelAfter(2000);

        try
        {
            long result = await Task.Run(
                () => CalculateWithCancellation(cts.Token),
                cts.Token);

            Console.WriteLine($"Wynik obliczeń: {result}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Obliczenia zostały anulowane");
        }
    }

    private static long CalculateWithCancellation(CancellationToken token)
    {
        long sum = 0;

        for (int i = 0; i < int.MaxValue; i++)
        {
            if (i % 10_000 == 0)
            {
                token.ThrowIfCancellationRequested();
            }

            sum += i;
        }

        return sum;
    }

    // 10. Podstawowe async-await.
    public static async Task DemonstrateAsyncAwaitAsync()
    {
        Console.WriteLine("\n--- Demonstracja async-await ---");
        Console.WriteLine("Rozpoczęcie operacji");

        await Task.Delay(2000);

        Console.WriteLine("Operacja zakończona");
    }

    // 11. Pobieranie danych HTTP.
    public static async Task DemonstrateHttpAsync()
    {
        Console.WriteLine("\n--- Pobieranie danych HTTP ---");

        try
        {
            string content = await DownloadDataAsync(
                "https://example.com",
                CancellationToken.None);

            Console.WriteLine($"Pobrano znaków: {content.Length}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Błąd HTTP: {ex.Message}");
        }
    }

    private static async Task<string> DownloadDataAsync(
        string url,
        CancellationToken token)
    {
        using HttpResponseMessage response = await Http.GetAsync(url, token);
        _ = response.EnsureSuccessStatusCode();

        string content = await response.Content.ReadAsStringAsync(token);
        return content;
    }
}