using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using _31241028457_TranQuocBao.Data;
using _31241028457_TranQuocBao.Models;

namespace _31241028457_TranQuocBao.Services;

public class CartService(ApplicationDbContext db, IHttpContextAccessor http)
{
    public const string SessionKey = "Cart";
    public const int MaximumQuantity = 99;
    private ISession Session => http.HttpContext!.Session;

    public static Dictionary<int, int> Read(ISession session)
    {
        var stored = session.GetString(SessionKey);
        return stored is null ? [] : JsonSerializer.Deserialize<Dictionary<int, int>>(stored) ?? [];
    }

    public void SetQuantity(int id, int quantity)
    {
        var items = Read(Session);
        if (quantity == 0) items.Remove(id);
        else items[id] = Math.Clamp(quantity, 1, MaximumQuantity);
        Session.SetString(SessionKey, JsonSerializer.Serialize(items));
    }

    public int GetQuantity(int id) => Read(Session).GetValueOrDefault(id);
    public void Clear() => Session.Remove(SessionKey);

    public async Task<CartPage> GetPageAsync()
    {
        var items = Read(Session);
        var ids = items.Keys.ToArray();
        var products = await db.Products.AsNoTracking().Where(x => ids.Contains(x.Id))
            .OrderBy(x => x.Name).ToListAsync();
        if (products.Count != items.Count)
        {
            var available = products.Select(x => x.Id).ToHashSet();
            foreach (var id in ids.Where(id => !available.Contains(id))) items.Remove(id);
            Session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }
        return new CartPage(products.Select(product => new CartLine(product, items[product.Id])).ToList());
    }
}
