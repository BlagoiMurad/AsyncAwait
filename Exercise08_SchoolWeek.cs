using System;
using System.IO;
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            await Task.WhenAll(
                File.WriteAllTextAsync("monday.txt", "Math, Programming"),
                File.WriteAllTextAsync("tuesday.txt", "English, History"),
                File.WriteAllTextAsync("wednesday.txt", "PE, Physics"));
            Console.WriteLine("3 files saved.");

            string[] days = await Task.WhenAll(
                File.ReadAllTextAsync("monday.txt"),
                File.ReadAllTextAsync("tuesday.txt"),
                File.ReadAllTextAsync("wednesday.txt"));
            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}
