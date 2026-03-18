using System;
using System.Net.Http.Json;
using YugiOH.Infrastructure.Http.Responses;

namespace YugiOH.Infrastructure.Http;

public class YgoApiClient(HttpClient _httpClient)
{
    public async Task<IEnumerable<YgoCardResponse>> GetAllCardsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<YgoApiWrapper>("cardinfo.php");
        Console.WriteLine(response);
        return response?.Data ?? [];
    }

    public async Task<YgoCardResponse?> GetCardByIdAsync(int id)
    {
        var response = await _httpClient.GetFromJsonAsync<YgoApiWrapper>($"cardinfo.php?id={id}");
        return response?.Data.FirstOrDefault();
    }

    public async Task<IEnumerable<YgoCardResponse>> SearchByNameAsync(string name)
    {
    name = Uri.EscapeDataString(name);
    HttpResponseMessage httpResponse = await _httpClient.GetAsync($"cardinfo.php?fname={name}");
    if (!httpResponse.IsSuccessStatusCode)
    {
        Console.WriteLine($"Error: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}");
        return Enumerable.Empty<YgoCardResponse>();
    }
    var response = await httpResponse.Content.ReadFromJsonAsync<YgoApiWrapper>();
    return response?.Data ?? [];
    }
}

 
public class YgoApiWrapper
{
    public List<YgoCardResponse> Data { get; set; } = [];
}