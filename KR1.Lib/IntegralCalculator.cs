using System.Diagnostics;

namespace KR1.Lib;

public class IntegralCalculator
{
    private readonly SemaphoreSlim _semaphore;

    public event Action<int>? Started;
    public event Action<int, int>? ProgressChanged;
    public event Action<int, double, long>? Completed;

    public IntegralCalculator(int maxThreads = 1)
    {
        _semaphore = new SemaphoreSlim(maxThreads, maxThreads);
    }

    public void Calculate()
    {
        _semaphore.Wait();
        try
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            if (Started != null)
            {
                Started(threadId);
            }

            var sw = Stopwatch.StartNew();

            double step = 0.00000001;
            double sum = 0;
            int lastPercent = -1;
            long totalSteps = (long)(1 / step);

            for (long i = 0; i < totalSteps; i++)
            {
                double x = i * step;
                sum += Math.Sin(x) * step;

                int percent = (int)(i * 100 / totalSteps);
                if (percent > lastPercent)
                {
                    lastPercent = percent;

                    // Задержка из 100000 формальных вычислений (выполняется на каждом проценте,
                    // иначе 10^8 * 10^5 итераций будут считаться часами)
                    double dummy = 1.0;
                    for (int j = 0; j < 100000; j++)
                    {
                        dummy = j * 1.0001;
                    }

                    if (ProgressChanged != null)
                    {
                        ProgressChanged(threadId, percent);
                    }
                }
            }

            if (ProgressChanged != null)
            {
                ProgressChanged(threadId, 100);
            }

            sw.Stop();
            if (Completed != null)
            {
                Completed(threadId, sum, sw.ElapsedTicks);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
