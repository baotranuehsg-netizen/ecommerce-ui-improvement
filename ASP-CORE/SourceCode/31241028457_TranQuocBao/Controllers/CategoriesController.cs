using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using _31241028457_TranQuocBao.Data;
using _31241028457_TranQuocBao.Models;

namespace _31241028457_TranQuocBao.Controllers;

[Authorize(Roles = "Administrator")]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Categories.AsNoTracking().Include(x => x.Products).OrderBy(x => x.Name).ToListAsync());

    public IActionResult Create() => View("Form", new Category());

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name")] Category input) =>
        await SaveAsync(new Category(), input.Name);

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View("Form", category);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Name")] Category input)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : await SaveAsync(category, input.Name);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.Include(x => x.Products).SingleOrDefaultAsync(x => x.Id == id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        if (await db.Products.AnyAsync(x => x.CategoryId == id))
        {
            TempData["Notice"] = "Hãy chuyển các sản phẩm sang thể loại khác trước khi xóa.";
            return RedirectToAction(nameof(Index));
        }
        db.Categories.Remove(category);
        try
        {
            await db.SaveChangesAsync();
            TempData["Notice"] = "Đã xóa thể loại.";
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 547 })
        {
            TempData["Notice"] = "Thể loại đang có sản phẩm.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(Category category, string? value)
    {
        var name = value?.Trim() ?? "";
        category.Name = name;
        if (name.Length < 2) ModelState.AddModelError(nameof(Category.Name), "Nhập tên thể loại từ 2 ký tự.");
        if (!ModelState.IsValid) return View("Form", category);
        if (category.Id == 0) db.Categories.Add(category);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError(nameof(Category.Name), "Tên thể loại đã tồn tại.");
            return View("Form", category);
        }
        TempData["Notice"] = "Đã lưu thể loại.";
        return RedirectToAction(nameof(Index));
    }
}
