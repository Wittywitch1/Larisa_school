using AndroneLarisaLab7_2.Models;

namespace AndroneLarisaLab7_2.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);   // Sarcina 1
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
}