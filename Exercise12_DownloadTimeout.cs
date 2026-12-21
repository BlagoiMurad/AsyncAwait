using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Exercise12
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main()
        {
            Console.Write("Timeout (ms): ");
            int ms = int.Parse(Console.ReadLine());
            Task<string> download = client.GetStringAsync("https://jsonplaceholder.typicode.com/photos");
            Task timeout = Task.Delay(ms);
            Task finished = await Task.WhenAny(download, timeout);
            if (finished == timeout)
            {
                Console.WriteLine($"Timeout! No answer in {ms} ms.");
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
    }
}
