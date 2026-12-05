using PriceBell;

using var client = new PriceBellClient(); // reads PRICEBELL_API_KEY
var response = await client.SearchGoogleShoppingAsync(new SearchGoogleShoppingParams { Query = "airpods pro 2" });
Console.WriteLine(response.Json);
