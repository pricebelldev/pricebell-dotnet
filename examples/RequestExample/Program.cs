using PriceBell;

using var client = new PriceBellClient(); // reads PRICEBELL_API_KEY
try
{
    var response = await client.RequestAsync("GET", "/account");
    Console.WriteLine(response.Text);
}
catch (PriceBellApiException exception)
{
    Console.Error.WriteLine($"HTTP {exception.StatusCode}: {exception.Message}");
}
