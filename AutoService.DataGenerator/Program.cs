using System.Net.Http.Json;
using AutoService.Data.Seed;

Console.WriteLine("[DataGenerator] Запуск генератора...");

var apiUrl = Environment.GetEnvironmentVariable("API_URL") ?? "http://localhost:5274";
using var http = new HttpClient { BaseAddress = new Uri(apiUrl) };

var data = BogusDataFactory.Generate(count: 10);
Console.WriteLine($"[DataGenerator] Сгенерировано: {data.Clients.Count} клиентов, {data.Mechanics.Count} механиков и т.д.");

try
{
    var resp = await http.PostAsJsonAsync("/api/seed/bulk", data);

    if (resp.IsSuccessStatusCode)
    {
        Console.WriteLine("[DataGenerator] УСПЕХ! Данные отправлены на сервер.");
    }
    else
    {
        Console.WriteLine($"[DataGenerator] Ошибка сервера: {resp.StatusCode}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"[DataGenerator] Не удалось связаться с сервером. Ошибка: {ex.Message}");
}

Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();
