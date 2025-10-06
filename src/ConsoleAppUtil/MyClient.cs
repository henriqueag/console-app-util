namespace ConsoleAppUtil;

public class MyClient1(HttpClient client)
{
    public async Task<string> GetTextAsync()
    {
        var response = await client.GetAsync("http://localhost:3000/api/mockoon/objects/employees/schema?q=1");
        var value = await response.Content.ReadAsStringAsync();
        return value;
    }
}

public class MyClient2(HttpClient client)
{
    public async Task<string> GetTextAsync()
    {
        var response = await client.GetAsync("http://localhost:3000/api/mockoon/objects/employees/schema?q=1");
        var value = await response.Content.ReadAsStringAsync();
        return value + nameof(MyClient2);
    }
}