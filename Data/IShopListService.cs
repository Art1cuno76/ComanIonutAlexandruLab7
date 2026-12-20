using ComanIonutAlexandruLab7.Models;

namespace ComanIonutAlexandruLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();

    Task<List<ShopList>> SearchShopListsAsync(string text);

    Task SaveShopListAsync(ShopList shopList);

    Task DeleteShopListAsync(ShopList shopList);
}