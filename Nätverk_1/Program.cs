

using System.Text.Json;
using Nätverk_1;

HttpClient client = new();
client.BaseAddress = new Uri("https://api.chucknorris.io/");
HttpResponseMessage result = client.GetAsync("jokes/random").Result;

string json =result.Content.ReadAsStringAsync().Result;
File.WriteAllText("chuck.json", json);

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};

Norris ChuckNorris = JsonSerializer.Deserialize<Norris>(json, options);
Console.WriteLine(ChuckNorris.Value);

Console.ReadLine();

