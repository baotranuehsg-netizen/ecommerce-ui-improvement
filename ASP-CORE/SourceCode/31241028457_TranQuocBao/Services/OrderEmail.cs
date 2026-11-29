using System.Net;
using System.Net.Mail;
using _31241028457_TranQuocBao.Models;

namespace _31241028457_TranQuocBao.Services;

public class OrderEmail(IConfiguration config, ILogger<OrderEmail> logger)
{
    public async Task<bool> TrySendAsync(Order order)
    {
        var address = config["Email:Address"];
        var password = config["Email:AppPassword"];
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(password)) return false;

        var items = string.Join(Environment.NewLine, order.Lines.Select(line =>
            $"{line.Quantity} × {line.ProductName}   {line.Quantity * line.UnitPrice:N0} ₫"));
        try
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(address, password)
            };
            using var message = new MailMessage(address, order.Shipping.Email,
                $"Trạm Vali | Xác nhận đơn hàng #{order.Id}",
                $"Cảm ơn {order.Shipping.Name}.\n\n{items}\n\nTổng tiền: {order.Total:N0} ₫\nĐịa chỉ: {order.Shipping.Address}");
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            await client.SendMailAsync(message, timeout.Token);
            return true;
        }
        catch (Exception error) when (error is SmtpException or FormatException or ArgumentException or OperationCanceledException)
        {
            logger.LogWarning("Could not send confirmation email for order {OrderId}.", order.Id);
            return false;
        }
    }
}
