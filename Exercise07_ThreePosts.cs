using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Exercise07
{
    class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Post[] posts = await Task.WhenAll(GetPostAsync(1), GetPostAsync(2), GetPostAsync(3));
            foreach (Post post in posts)
            {
                Console.WriteLine($"Post {post.Id}: {post.Title}");
            }
            Console.WriteLine($"Downloaded 3 posts in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<Post> GetPostAsync(int id)
        {
            string json = await client.GetStringAsync($"https://jsonplaceholder.typicode.com/posts/{id}");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<Post>(json, options);
        }
    }
}
