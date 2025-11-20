using System;
using System.Diagnostics;
using System.Threading;
class Program
{
    static bool running = true;
    static void Main()
    {
        Console.WriteLine("Running 20 threads(~70% CPU for 1 minute)...");
        int coreCount = 20;
        Thread[] threads = new Thread[coreCount];
        for (int i = 0; i < coreCount; i++)
        {
            threads[i] = new Thread(Work); threads[i].Start();

        }
        Thread.Sleep(60000);
        running = false;
        foreach (var t in threads)
            t.Join();
        Console.WriteLine("Done.Check CPU usage in Task Manager.");
    }
    static void Work()
    {
        var sw = new Stopwatch();
        while (running)
        {
            sw.Restart();
            while (sw.ElapsedMilliseconds < 70)

            {
                Math.Sqrt(12345.6789);
            }
            Thread.Sleep(30);
        }
    }
}