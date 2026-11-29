using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using _31241028457_TranQuocBao.Data;
using _31241028457_TranQuocBao.Models;
using _31241028457_TranQuocBao.Services;

namespace _31241028457_TranQuocBao.Controllers;

public class CartController(ApplicationDbContext db, CartService cart, OrderEmail email) : Controller
{
    private const string CheckoutKey = "CheckoutId";
    private const string ReceiptKey = "Receipt";

    public async Task<IActionResult> Index() => View(await cart.GetPageAsync());

    [HttpPost]
    public async Task<IActionResult> Add(int id)
    {
        if (!await db.Products.AnyAsync(x => x.Id == id)) return NotFound();
        var quantity = cart.GetQuantity(id);
        cart.SetQuantity(id, quantity + 1);
        TempData["Notice"] = quantity >= CartService.MaximumQuantity
            ? "Số lượng đã đạt giới hạn 99." : "Đã thêm vali vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Update(int id, int quantity)
    {
        if (!ModelState.IsValid || quantity is < 1 or > CartService.MaximumQuantity)
            TempData["Notice"] = "Số lượng phải từ 1 đến 99.";
        else if (cart.GetQuantity(id) > 0)
            cart.SetQuantity(id, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        cart.SetQuantity(id, 0);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Checkout()
    {
        var page = await cart.GetPageAsync();
        if (page.Lines.Count == 0) return RedirectToAction(nameof(Index));
        var token = HttpContext.Session.GetString(CheckoutKey) ?? Guid.NewGuid().ToString("N");
        HttpContext.Session.SetString(CheckoutKey, token);
        return CheckoutView(new CheckoutInput(), page, token);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutInput input, string token)
    {
        var activeToken = HttpContext.Session.GetString(CheckoutKey);
        if (string.IsNullOrEmpty(activeToken) || token != activeToken)
            return RedirectToAction(nameof(Checkout));

        var page = await cart.GetPageAsync();
        if (page.Lines.Count == 0) return RedirectToAction(nameof(Index));
        if (!ModelState.IsValid) return CheckoutView(input, page, token);

        var order = new Order
        {
            CheckoutToken = token,
            Total = page.Total,
            Shipping = new ShippingDetail
            {
                Name = input.Name.Trim(), Email = input.Email.Trim(),
                Address = input.Address.Trim(), Phone = input.Phone.Trim()
            },
            Lines = page.Lines.Select(line => new OrderLine
            {
                ProductId = line.Product.Id, ProductName = line.Product.Name,
                Quantity = line.Quantity, UnitPrice = line.Product.Price
            }).ToList()
        };
        db.Orders.Add(order);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException failure) when (failure.InnerException is SqlException { Number: 2601 or 2627 })
        {
            var existing = await db.Orders.AsNoTracking().SingleAsync(x => x.CheckoutToken == token);
            await FinishAsync(new OrderReceipt(existing.Id, existing.Total, false));
            return RedirectToAction(nameof(Completed));
        }
        await FinishAsync(new OrderReceipt(order.Id, order.Total, await email.TrySendAsync(order)));
        return RedirectToAction(nameof(Completed));
    }

    public IActionResult Completed()
    {
        var receipt = HttpContext.Session.GetString(ReceiptKey);
        return receipt is null ? RedirectToAction(nameof(Index)) : View(JsonSerializer.Deserialize<OrderReceipt>(receipt));
    }

    private IActionResult CheckoutView(CheckoutInput input, CartPage page, string token)
    {
        ViewBag.Cart = page;
        ViewBag.CheckoutId = token;
        return View("Checkout", input);
    }

    private async Task FinishAsync(OrderReceipt receipt)
    {
        cart.Clear();
        HttpContext.Session.Remove(CheckoutKey);
        HttpContext.Session.SetString(ReceiptKey, JsonSerializer.Serialize(receipt));
        await HttpContext.Session.CommitAsync();
    }
}
