using System.Text.Json;

namespace KR1.Lib;

// Вариант 5: автопарк (количество автомобилей, у которых техосмотр в текущем году)
public class Car
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int InspectionYear { get; set; }
}

public class StreamService<T>
{
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public async Task WriteToStreamAsync(Stream stream, IEnumerable<T> data, IProgress<string> progress)
    {
        progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: вход в WriteToStreamAsync");

        await _semaphore.WaitAsync();
        try
        {
            progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: начало записи в поток");

            // Задержка, чтобы запись выполнялась 3-5 секунд
            await Task.Delay(3500);
            await JsonSerializer.SerializeAsync(stream, data);

            progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: завершение записи в поток");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CopyFromStreamAsync(Stream stream, string filename, IProgress<string> progress)
    {
        progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: вход в CopyFromStreamAsync");

        await _semaphore.WaitAsync();
        try
        {
            progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: начало чтения из потока и записи в файл");

            stream.Position = 0;
            await using (var fileStream = File.Create(filename))
            {
                await stream.CopyToAsync(fileStream);
            }

            progress.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: завершение копирования в файл");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<int> GetStatisticsAsync(string fileName, Func<T, bool> filter)
    {
        await using (var fileStream = File.OpenRead(fileName))
        {
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream);
            if (items == null)
            {
                return 0;
            }

            return items.Count(filter);
        }
    }
}
