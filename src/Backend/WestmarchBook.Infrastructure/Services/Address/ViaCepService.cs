using System.Net.Http.Json;
using System.Text.RegularExpressions;
using WestmarchBook.Domain.Services.Address;

namespace WestmarchBook.Infrastructure.Services.Address;

public class ViaCepService : IViaCepService
{
    private readonly HttpClient _httpClient;

    public ViaCepService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ViaCepResponseJson?> GetAddressByZipCodeAsync(string zipCode)
    {
        var cleanZipCode = Regex.Replace(zipCode ?? string.Empty, @"\D", "");

        if (cleanZipCode.Length != 8)
            return null;

        try
        {
            var response = await _httpClient.GetAsync($"https://viacep.com.br/ws/{cleanZipCode}/json/");

            if (!response.IsSuccessStatusCode)
                return null;

            var data = await response.Content.ReadFromJsonAsync<ViaCepResponseJson>();

            if (data is null || data.Erro)
                return null;

            return data;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }
}
