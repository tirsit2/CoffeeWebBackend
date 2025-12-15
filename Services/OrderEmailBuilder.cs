using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Services;

public static class OrderEmailBuilder
{
    public static string BuildOrderConfirmationEmail(Order order)
    {
        var itemsList = string.Join("", order.CartItems.Select(i =>
            $"<tr><td>{i.Name}</td><td>{i.Quantity}</td><td>${i.Price:F2}</td><td>${i.Price * i.Quantity:F2}</td></tr>"
        ));

        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; color: #333;'>
                <h2 style='color:#6b4226;'>Thank you for your order, {order.CustomerName}!</h2>
                <p>Your order ID is <strong>{order.Id}</strong> placed on {order.Date.ToLocalTime():f}.</p>
                <table style='width:100%; border-collapse: collapse; margin-top: 15px;'>
                    <thead>
                        <tr style='background-color:#f3f3f3;'>
                            <th style='padding:8px; text-align:left;'>Item</th>
                            <th style='padding:8px; text-align:left;'>Qty</th>
                            <th style='padding:8px; text-align:left;'>Price</th>
                            <th style='padding:8px; text-align:left;'>Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        {itemsList}
                    </tbody>
                </table>
                <h3 style='margin-top:15px;'>Order Total: ${order.Total:F2}</h3>
                <p>We will notify you when your order is shipped.</p>
                <hr />
                <p style='font-size:12px;'>Coffee Shop Inc. | This is an automated email.</p>
            </body>
            </html>
        ";
    }
    public static string BuildStatusUpdateEmail(Order order)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; color: #333;'>
                <h2 style='color:#6b4226;'>Hello {order.CustomerName},</h2>
                <p>Your order <strong>#{order.Id}</strong> status has been updated to: 
                <strong style='color:#6b4226;'>{order.Status.ToUpper()}</strong>.</p>
                <p>Thank you for shopping with Coffee Shop!</p>
                <hr />
                <p style='font-size:12px;'>Coffee Shop Inc. | This is an automated email.</p>
            </body>
            </html>
        ";
    }
}