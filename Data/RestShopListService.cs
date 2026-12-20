using System.Net;
using System.Net.Http.Json;
using AndroneLarisaLab7_2.Models;

namespace AndroneLarisaLab7_2.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET api/shoplists → 200 OK + listele in format JSON
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists") ?? [];
    }

    // Sarcina 1 
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        string url = $"api/shoplists/search?text={Uri.EscapeDataString(text)}";
        return await client.GetFromJsonAsync<List<ShopList>>(url) ?? [];
    }

    // lista noua (ID = 0) → POST; lista existenta → PUT
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        // Sarcina 2 - 409 Conflict = descriere duplicata
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new InvalidOperationException("Există deja o listă cu această descriere.");
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id} → 204 No Content
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/shoplists/{slist.ID}");
        response.EnsureSuccessStatusCode();
    }
}