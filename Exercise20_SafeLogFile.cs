using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Exercise20
{
    class Program
    {
        static SemaphoreSlim gate = new SemaphoreSlim(1, 1);

        static async Task Main()
        {
            await File.WriteAllTextAsync("log.txt", "");
            await Task.WhenAll(WorkAsync(1), WorkAsync(2), WorkAsync(3), WorkAsync(4), WorkAsync(5));
            string[] lines = await File.ReadAllLinesAsync("log.txt");
            Console.WriteLine($"Lines in log: {lines.Length}");
        }

        static async Task WorkAsync(int id)
        {
            await Task.Delay(500);
            await gate.WaitAsync();
            try
            {
                await File.AppendAllTextAsync("log.txt", $"Task {id} finished" + Environment.NewLine);
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
