using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _31241028457_TranQuocBao.Models;

namespace _31241028457_TranQuocBao.Data;

public static class StoreSetup
{
    public static async Task CreateAdminAsync(IServiceProvider services, IConfiguration configuration)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Set Admin:Email before setting up the administrator.");

        using var scope = services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        const string adminRole = "Administrator";
        if (!await roles.RoleExistsAsync(adminRole)) Ensure(await roles.CreateAsync(new IdentityRole(adminRole)));
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Set Admin:Password for a new administrator.");
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            Ensure(await users.CreateAsync(user, password));
        }
        else if (!user.EmailConfirmed)
        {
            user.EmailConfirmed = true;
            Ensure(await users.UpdateAsync(user));
        }
        if (!await users.IsInRoleAsync(user, adminRole)) Ensure(await users.AddToRoleAsync(user, adminRole));
        Console.WriteLine("Administrator is ready.");
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }

    public static async Task SeedDemoAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (await db.Categories.AnyAsync() || await db.Products.AnyAsync()) return;

        var carryOn = new Category { Name = "Vali xách tay" };
        var medium = new Category { Name = "Vali cỡ trung" };
        var large = new Category { Name = "Vali cỡ lớn" };
        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30));
        db.Products.AddRange(
            Item("Aero Cabin 20", "Vali xách tay vỏ cứng xanh cobalt, bánh xe xoay 360° và tay kéo hợp kim.", 1290000, 5, carryOn, "aero"),
            Item("Metro Check 28", "Vali ký gửi màu than, ngăn đôi và đai cố định hành lý cho chuyến đi dài.", 2490000, 5, large, "metro"),
            Item("Ivory Cabin 20", "Vali xách tay màu ngà với chi tiết màu nâu, phù hợp cho chuyến đi ngắn.", 1490000, 4, carryOn, "ivory"),
            Item("Sage Voyage 24", "Vali cỡ trung màu xanh lá nhạt, có vách ngăn khóa kéo và bốn bánh đôi.", 1890000, 5, medium, "sage"),
            Item("Dune Check 28", "Vali cỡ lớn màu cát, vỏ cứng có gân và khoang chứa rộng.", 2690000, 4, large, "dune"),
            Item("Silver Route 24", "Vali cỡ trung màu bạc, thiết kế vỏ có rãnh và tay xách bên hông.", 2190000, 5, medium, "silver"));
        await db.SaveChangesAsync();

        Product Item(string name, string summary, decimal price, int rating, Category category, string photo) => new()
        {
            Name = name, Summary = summary, Price = price, Rating = rating, Category = category,
            ReleaseDate = date, ImagePath = $"/images/{photo}.jpg"
        };
    }
}
