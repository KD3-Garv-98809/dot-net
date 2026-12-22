using System.Net.Http.Json;

class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
}

class Program
{
    static async Task Main()
    {
        using var client = new HttpClient();
        try
        {
            var post = await client.GetFromJsonAsync<Post>("https://jsonplaceholder.typicode.com/posts/1");
            Console.WriteLine(post.Id + ": " + post.Title);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine("Request failed: " + ex.Message);
        }
    }
}
