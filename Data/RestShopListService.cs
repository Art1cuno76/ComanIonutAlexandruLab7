using System.Net.Http.Json;
using ComanIonutAlexandruLab7.Models;
using System.Net;

namespace ComanIonutAlexandruLab7.Data;

public class RestShopListService : IShopListService
{
    private readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            "api/shoplists") ?? [];
    }

    public async Task SaveShopListAsync(ShopList shopList)
    {
        HttpResponseMessage response = shopList.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", shopList)
            : await client.PutAsJsonAsync(
                $"api/shoplists/{shopList.ID}", shopList);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new HttpRequestException(
                "Există deja o listă cu această descriere.");
        }

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShopListAsync(ShopList shopList)
    {
        HttpResponseMessage response = await client.DeleteAsync(
            $"api/shoplists/{shopList.ID}");

        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        string query = Uri.EscapeDataString(text);

        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={query}") ?? [];
    }

}