
using static System.Net.WebRequestMethods;

await AsyncExamples.RunTaskWithoutResultAsync();
await AsyncExamples.RunTaskWithResultAsync();
await AsyncExamples.RunSeveralTasksAsync();
await AsyncExamples.GetResultAsync();
await AsyncExamples.GetMultipleResultsAsync();
await AsyncExamples.HandleExceptionAsync();
await AsyncExamples.CancelWithTokenAsync();
await AsyncExamples.CancelAfterAsync();
await AsyncExamples.CancelCpuWorkAsync();

await AsyncExamples.DemonstrateAsyncAwaitAsync();
await AsyncExamples.DemonstrateHttpAsync();


// Nie zaleca się:
int result = AsyncExamples.CalculateAsync().Result;
AsyncExamples.DemonstrateHttpAsync().Wait();

// Zalecane:
result = await AsyncExamples.CalculateAsync();
await AsyncExamples.DemonstrateHttpAsync();


// Nie zaleca się:
//Fire & Forget
static async void ProcessData1Async()
{
    await Task.Delay(1000);
}

// Zalecane:
static async Task ProcessData2Async()
{
    await Task.Delay(1000);
}


// Nie zaleca się – blokuje wątek:
static async Task Process1Async()
{
    Thread.Sleep(3000);
}

// Zalecane – asynchroniczne oczekiwanie:
static async Task Process2Async()
{
    await Task.Delay(3000);
}


// Niepotrzebne opakowanie operacji HTTP w Task.Run():
string content1 = await Task.Run(() => new HttpClient().GetStringAsync("url"));

// Zalecane:
string content2 = await new HttpClient().GetStringAsync("url");