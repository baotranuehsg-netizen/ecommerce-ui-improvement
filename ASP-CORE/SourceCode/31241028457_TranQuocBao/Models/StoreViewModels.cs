using System.ComponentModel.DataAnnotations;

namespace _31241028457_TranQuocBao.Models;

public class ProductInput
{
    [Display(Name = "Tên sản phẩm"), Required(ErrorMessage = "Nhập tên sản phẩm."), StringLength(200, MinimumLength = 3)]
    public string Name { get; set; } = "";
    [Display(Name = "Tóm tắt"), Required(ErrorMessage = "Nhập tóm tắt."), StringLength(2000, MinimumLength = 11)]
    public string Summary { get; set; } = "";
    [Display(Name = "Ngày phát hành"), Required(ErrorMessage = "Chọn ngày phát hành."), DataType(DataType.Date)]
    public DateOnly? ReleaseDate { get; set; }
    [Display(Name = "Giá (₫)"), Range(typeof(decimal), "5000.01", "999999999", ErrorMessage = "Giá phải lớn hơn 5.000 ₫.")]
    public decimal Price { get; set; }
    [Display(Name = "Xếp hạng"), Range(1, 5, ErrorMessage = "Chọn xếp hạng từ 1 đến 5.")]
    public int Rating { get; set; } = 5;
    [Display(Name = "Thể loại"), Range(1, int.MaxValue, ErrorMessage = "Chọn thể loại.")]
    public int CategoryId { get; set; }
    [Display(Name = "Ảnh sản phẩm")]
    public IFormFile? PictureUpload { get; set; }
}

public class CheckoutInput
{
    [Display(Name = "Họ và tên"), Required(ErrorMessage = "Nhập họ và tên."), StringLength(100)]
    public string Name { get; set; } = "";

    [Display(Name = "Email"), Required(ErrorMessage = "Nhập email."), EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(160)]
    public string Email { get; set; } = "";

    [Display(Name = "Địa chỉ giao hàng"), Required(ErrorMessage = "Nhập địa chỉ giao hàng."), StringLength(320)]
    public string Address { get; set; } = "";

    [Display(Name = "Số điện thoại"), Required(ErrorMessage = "Nhập số điện thoại."), Phone(ErrorMessage = "Số điện thoại không hợp lệ."), StringLength(24)]
    public string Phone { get; set; } = "";
}

public record CatalogPage(IReadOnlyList<Product> Products, IReadOnlyList<Category> Categories, int? CategoryId, string? Query);
public record CartLine(Product Product, int Quantity)
{
    public decimal Subtotal => Product.Price * Quantity;
}
public record CartPage(IReadOnlyList<CartLine> Lines)
{
    public decimal Total => Lines.Sum(line => line.Subtotal);
}
public record OrderReceipt(int Id, decimal Total, bool EmailSent);
