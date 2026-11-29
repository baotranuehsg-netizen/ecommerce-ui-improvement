using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace _31241028457_TranQuocBao.Models;

public class Category
{
    public int Id { get; set; }
    [Display(Name = "Tên thể loại"), Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = "";
    [MaxLength(2000)]
    public string Summary { get; set; } = "";
    public DateOnly ReleaseDate { get; set; }
    [Precision(18, 2)]
    public decimal Price { get; set; }
    public int Rating { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    [MaxLength(250)]
    public string ImagePath { get; set; } = "/images/no-image.jpg";
}

public class Order
{
    public int Id { get; set; }
    [MaxLength(32)]
    public string CheckoutToken { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    [Precision(18, 2)]
    public decimal Total { get; set; }
    public ShippingDetail Shipping { get; set; } = null!;
    public List<OrderLine> Lines { get; set; } = [];
}

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [MaxLength(200)]
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }
}

public class ShippingDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    [MaxLength(100)]
    public string Name { get; set; } = "";
    [MaxLength(160)]
    public string Email { get; set; } = "";
    [MaxLength(320)]
    public string Address { get; set; } = "";
    [MaxLength(24)]
    public string Phone { get; set; } = "";
}
