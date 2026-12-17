using KR1.Lib;

namespace Task1.App;

class Program
{
    private static readonly object ConsoleLock = new object();

    static void Main(string[] args)
    {
        // 1. Запуск в отдельном потоке с прогресс-баром
        Console.WriteLine("--- 1. Один поток ---");
        var calc1 = new IntegralCalculator();
        calc1.ProgressChanged += PrintProgress;
        calc1.Completed += (id, res, ticks) =>
        {
            lock (ConsoleLock)
            {
                Console.WriteLine($"\nПоток {id}: Завершен с результатом: {res} (время: {ticks} ticks)");
            }
        };

        var t = new Thread(calc1.Calculate);
        t.Start();
        t.Join();

        // 2. Два потока с приоритетами Highest и Lowest
        Console.WriteLine("\n--- 2. Два потока (Highest и Lowest) ---");
        var calcHigh = new IntegralCalculator();
        var calcLow = new IntegralCalculator();
        calcHigh.Completed += (id, res, ticks) =>
            Console.WriteLine($"Поток {id} (Highest): Завершен с результатом: {res}, время: {ticks} ticks");
        calcLow.Completed += (id, res, ticks) =>
            Console.WriteLine($"Поток {id} (Lowest): Завершен с результатом: {res}, время: {ticks} ticks");

        var tHigh = new Thread(calcHigh.Calculate);
        tHigh.Priority = ThreadPriority.Highest;
        var tLow = new Thread(calcLow.Calculate);
        tLow.Priority = ThreadPriority.Lowest;
        tHigh.Start();
        tLow.Start();
        tHigh.Join();
        tLow.Join();

        // 3. 5 потоков, одновременно работает только 1
        Console.WriteLine("\n--- 3. 5 потоков (одновременно 1) ---");
        RunMultipleThreads(5, 1);

        // 4. 5 потоков, одновременно работают 2
        Console.WriteLine("\n--- 4. 5 потоков (одновременно 2) ---");
        RunMultipleThreads(5, 2);
    }

    static void RunMultipleThreads(int threadCount, int maxConcurrent)
    {
        var calc = new IntegralCalculator(maxConcurrent);
        calc.Started += id =>
        {
            lock (ConsoleLock)
            {
                Console.WriteLine($"Поток {id}: начал работу");
            }
        };
        calc.Completed += (id, res, ticks) =>
        {
            lock (ConsoleLock)
            {
                Console.WriteLine($"Поток {id}: Завершен с результатом: {res} (время: {ticks} ticks)");
            }
        };

        var threads = new Thread[threadCount];
        for (int i = 0; i < threadCount; i++)
        {
            threads[i] = new Thread(calc.Calculate);
            threads[i].Start();
        }

        foreach (var thread in threads)
            thread.Join();
    }

    static void PrintProgress(int threadId, int percent)
    {
        int progressLength = 20;
        int filled = percent * progressLength / 100;
        string bar;
        if (filled > 0)
        {
            bar = new string('=', filled - 1) + ">" + new string(' ', progressLength - filled);
        }
        else
        {
            bar = new string(' ', progressLength);
        }

        lock (ConsoleLock)
        {
            Console.Write($"\rПоток {threadId}: [{bar}] {percent}%   ");
        }
    }
}
