using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241028457_TranQuocBao.Data;
using _31241028457_TranQuocBao.Models;
using _31241028457_TranQuocBao.Services;

namespace _31241028457_TranQuocBao.Controllers;

[Authorize(Roles = "Administrator")]
public class ProductsController(ApplicationDbContext db, ProductImages images) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? q, int? categoryId)
    {
        var query = db.Products.AsNoTracking().Include(x => x.Category).AsQueryable();
        q = q?.Trim();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.Name.Contains(q));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        var products = await query.OrderBy(x => x.Id).ToListAsync();
        var categories = await db.Categories.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        return View(new CatalogPage(products, categories, categoryId, q));
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products.AsNoTracking().Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }

    public async Task<IActionResult> Manage() =>
        View(await db.Products.AsNoTracking().Include(x => x.Category).OrderBy(x => x.Name).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await SetFormOptionsAsync(null);
        return View("Form", new ProductInput { ReleaseDate = Today.AddDays(1) });
    }

    [HttpPost]
    [RequestFormLimits(MultipartBodyLengthLimit = 5 * 1024 * 1024)]
    public async Task<IActionResult> Create(ProductInput input) => await SaveAsync(new Product(), input);

    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await SetFormOptionsAsync(product);
        return View("Form", new ProductInput
        {
            Name = product.Name, Summary = product.Summary, ReleaseDate = product.ReleaseDate,
            Price = product.Price, Rating = product.Rating, CategoryId = product.CategoryId
        });
    }

    [HttpPost]
    [RequestFormLimits(MultipartBodyLengthLimit = 5 * 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, ProductInput input)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : await SaveAsync(product, input);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        images.DeleteUpload(product.ImagePath);
        TempData["Notice"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Manage));
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

    private async Task<IActionResult> SaveAsync(Product product, ProductInput input)
    {
        var name = input.Name?.Trim() ?? "";
        var summary = input.Summary?.Trim() ?? "";
        if (name.Length < 3) ModelState.AddModelError(nameof(input.Name), "Tên cần ít nhất 3 ký tự.");
        if (summary.Length < 11) ModelState.AddModelError(nameof(input.Summary), "Tóm tắt cần trên 10 ký tự.");
        if (input.ReleaseDate <= Today && (product.Id == 0 || input.ReleaseDate != product.ReleaseDate))
            ModelState.AddModelError(nameof(input.ReleaseDate), "Chọn ngày sau ngày hôm nay.");
        if (!await db.Categories.AnyAsync(x => x.Id == input.CategoryId))
            ModelState.AddModelError(nameof(input.CategoryId), "Thể loại không tồn tại.");

        var previousPath = product.ImagePath;
        string? newPath = null;
        if (ModelState.IsValid && input.PictureUpload is not null)
        {
            try { newPath = await images.SaveAsync(input.PictureUpload); }
            catch (InvalidDataException error) { ModelState.AddModelError(nameof(input.PictureUpload), error.Message); }
        }
        if (!ModelState.IsValid)
        {
            await SetFormOptionsAsync(product.Id == 0 ? null : product);
            return View("Form", input);
        }

        product.Name = name;
        product.Summary = summary;
        product.ReleaseDate = input.ReleaseDate!.Value;
        product.Price = input.Price;
        product.Rating = input.Rating;
        product.CategoryId = input.CategoryId;
        product.ImagePath = newPath ?? previousPath;
        if (product.Id == 0) db.Products.Add(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            images.DeleteUpload(newPath);
            return Conflict("Sản phẩm đã thay đổi. Hãy tải lại danh sách.");
        }
        catch
        {
            images.DeleteUpload(newPath);
            throw;
        }
        if (newPath is not null) images.DeleteUpload(previousPath);
        TempData["Notice"] = "Đã lưu sản phẩm.";
        return RedirectToAction(nameof(Manage));
    }

    private async Task SetFormOptionsAsync(Product? product)
    {
        var categories = await db.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", product?.CategoryId);
        ViewBag.ProductId = product?.Id;
        ViewBag.CurrentImage = product?.ImagePath;
    }
}
