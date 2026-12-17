using KR1.Lib;

namespace Task2.App;

class Program
{
    static async Task Main(string[] args)
    {
        int currentYear = DateTime.Now.Year;

        
        var cars = new List<Car>(1000);
        for (int i = 1; i <= 1000; i++)
        {
            cars.Add(new Car
            {
                Id = i,
                Name = $"Автомобиль {i}",
                InspectionYear = Random.Shared.Next(2024, 2029)
            });
        }

        // Номер потока и сообщение о начале работы
        Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: начало работы");

        var service = new StreamService<Car>();
        var progress = new Progress<string>(msg => Console.WriteLine(msg));
        string fileName = "cars.json";

        using (var memoryStream = new MemoryStream())
        {
            // Синхронно (Task.Run без await) запускаем методы 1 и 2 с задержкой 150 мс
            var writeTask = Task.Run(() => service.WriteToStreamAsync(memoryStream, cars, progress));
            Thread.Sleep(150);
            var copyTask = Task.Run(() => service.CopyFromStreamAsync(memoryStream, fileName, progress));

            // Сообщение о запуске потоков 1 и 2
            Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: потоки 1 и 2 запущены");

            // Ожидание завершения методов 1 и 2
            await Task.WhenAll(writeTask, copyTask);
        }

        // Асинхронное получение статистики и вывод в консоль
        int count = await service.GetStatisticsAsync(fileName, c => c.InspectionYear == currentYear);
        Console.WriteLine($"Автомобилей с техосмотром в {currentYear} году: {count}");
    }
}
