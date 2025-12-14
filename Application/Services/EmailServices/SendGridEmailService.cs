using Application.Interfaces;
using Application.Models.Ecommerce.Orders;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Infrastructure.Services
{
    public class SendGridEmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<SendGridEmailService> _logger;
        private readonly string _apiKey;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public SendGridEmailService(IConfiguration config, ILogger<SendGridEmailService> logger)
        {
            _config = config;
            _logger = logger;
            _apiKey = _config["SendGrid:ApiKey"];
            _fromEmail = "ecomdevdior@gmail.com";
            _fromName = "E-Commerce App";
        }

        public async Task<bool> SendOrderConfirmEmailAsync(OrderModel order)
        {
            var customerEmail = order.OrderAddresses.FirstOrDefault()?.Email;
            if (string.IsNullOrEmpty(customerEmail)) return false;

            var subject = $"Order #{order.OrderId} Confirmed";
            var totalAmount = order.OrderItems.Sum(x => x.UnitPrice * x.Quantity);
            string arrivalDate = DateTime.UtcNow.AddDays(5).ToString("dddd, MMMM dd");


            string itemRowsHtml = "";
            foreach (var item in order.OrderItems)
            {
                itemRowsHtml += $@"
                        <tr>
                            <td style='padding: 12px; border-bottom: 1px solid #eee; color: #333;'>Product #{item.ProductId}</td>
                            <td style='padding: 12px; border-bottom: 1px solid #eee; text-align: center; color: #333;'>{item.Quantity}</td>
                            <td style='padding: 12px; border-bottom: 1px solid #eee; text-align: right; color: #333;'>₹{item.UnitPrice:0.00}</td>
                        </tr>";
            }

            // 3. The Full HTML String
            string htmlContent = $@"
                    <!DOCTYPE html>
                    <html>
                    <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px;'>
                        <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.05);'>
        
                            <div style='background-color: #2874f0; padding: 30px 20px; text-align: center;'>
                                <h1 style='margin: 0; font-size: 26px; color: #ffffff;'>Order Confirmed!</h1>
                                <p style='margin: 5px 0 0; color: #e0e0e0; font-size: 16px;'>Order #{order.OrderId}</p>
                            </div>

                            <div style='padding: 25px 20px 10px 20px; text-align: center; background-color: #fff;'>
                                <table width='100%' cellpadding='0' cellspacing='0' style='max-width: 350px; margin: 0 auto;'>
                                    <tr>
                                        <td align='center' width='33%' style='position: relative;'>
                                            <div style='width: 18px; height: 18px; border-radius: 50%; background-color: #28a745; margin: 0 auto; z-index: 2; position: relative;'></div>
                                            <div style='font-size: 12px; font-weight: bold; color: #28a745; margin-top: 8px;'>Placed</div>
                                        </td>
                                        <td align='center' width='33%' style='position: relative;'>
                                            <div style='width: 18px; height: 18px; border-radius: 50%; background-color: #e0e0e0; margin: 0 auto; z-index: 2; position: relative;'></div>
                                            <div style='font-size: 12px; font-weight: bold; color: #ccc; margin-top: 8px;'>Packed</div>
                                        </td>
                                        <td align='center' width='33%' style='position: relative;'>
                                            <div style='width: 18px; height: 18px; border-radius: 50%; background-color: #e0e0e0; margin: 0 auto; z-index: 2; position: relative;'></div>
                                            <div style='font-size: 12px; font-weight: bold; color: #ccc; margin-top: 8px;'>Shipped</div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan='3'>
                                            <div style='height: 4px; background: linear-gradient(to right, #28a745 16%, #e0e0e0 16%); border-radius: 2px; margin-top: -32px; position: relative; z-index: 1;'></div>
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <div style='background-color: #e3fcf0; padding: 20px; text-align: center; border-bottom: 2px solid #28a745; margin-top: 15px;'>
                                <h2 style='color: #155724; margin: 0; font-size: 18px;'>Arriving by {arrivalDate}</h2>
                                <p style='color: #155724; margin: 5px 0 0; font-size: 14px;'>We have received your order and are processing it.</p>
                            </div>

                            <div style='padding: 25px;'>
                                <h3 style='border-bottom: 2px solid #f0f0f0; padding-bottom: 10px; color: #333; margin-top: 0;'>Items Ordered</h3>
                                <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                                    <thead>
                                        <tr style='background-color: #f9f9f9; color: #777;'>
                                            <th style='padding: 10px; text-align: left;'>Item</th>
                                            <th style='padding: 10px; text-align: center;'>Qty</th>
                                            <th style='padding: 10px; text-align: right;'>Price</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {itemRowsHtml}
                                    </tbody>
                                    <tfoot>
                                        <tr>
                                            <td colspan='2' style='padding: 15px 10px; text-align: right; font-weight: bold; color: #555;'>Grand Total:</td>
                                            <td style='padding: 15px 10px; text-align: right; font-weight: bold; color: #2874f0; font-size: 18px;'>
                                                ₹{totalAmount:0.00}
                                            </td>
                                        </tr>
                                    </tfoot>
                                </table>
                            </div>

                            <div style='padding: 25px; background-color: #fcfcfc; border-top: 1px solid #eee;'>
                                <table width='100%' cellpadding='0' cellspacing='0'>
                                    <tr>
                                        <td valign='top' width='50%' style='padding-right: 15px;'>
                                            <h4 style='margin: 0 0 10px 0; color: #555; font-size: 14px; text-transform: uppercase;'>📍 Shipping Address</h4>
                                            <p style='margin: 0; color: #666; font-size: 14px; line-height: 1.6;'>
                                                <strong>{order.OrderAddresses.FirstOrDefault()?.FirstName} {order.OrderAddresses.FirstOrDefault()?.LastName}</strong><br/>
                                                {order.OrderAddresses.FirstOrDefault()?.AddressLine1}<br/>
                                                {order.OrderAddresses.FirstOrDefault()?.City} - {order.OrderAddresses.FirstOrDefault()?.PostalCode}<br/>
                                                📞 {order.OrderAddresses.FirstOrDefault()?.Phone}
                                            </p>
                                        </td>
                                        <td valign='top' width='50%' style='padding-left: 15px; border-left: 1px solid #eee;'>
                                            <h4 style='margin: 0 0 10px 0; color: #555; font-size: 14px; text-transform: uppercase;'>💳 Payment Method</h4>
                                            <p style='margin: 0; color: #666; font-size: 14px;'>
                                                Prepaid (Credit Card)<br/>
                                                <span style='color: #28a745; font-weight: bold; background: #e3fcf0; padding: 2px 6px; border-radius: 4px; font-size: 12px; display: inline-block; margin-top: 5px;'>PAID</span>
                                            </p>
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <div style='background-color: #f4f4f4; padding: 20px; text-align: center; color: #999; font-size: 12px;'>
                                <p style='margin: 0;'>Need help? <a href='#' style='color: #2874f0; text-decoration: none;'>Contact Support</a></p>
                                <p style='margin: 10px 0 0;'>© 2025 E-Commerce Shop. All rights reserved.</p>
                            </div>
                        </div>
                    </body>
                    </html>";

            return await SendEmailHelper(customerEmail, subject, htmlContent);
        }

        // 2. ORDER STATUS UPDATE EMAIL (New & Dynamic)
        public async Task<bool> SendOrderStatusUpdateAsync(OrderModel order, string status)
        {
            var customerEmail = order.OrderAddresses.FirstOrDefault()?.Email;
            if (string.IsNullOrEmpty(customerEmail)) return false;

            // Determine Progress Bar Step
            int step = 1;
            if (status.Contains("Packed", StringComparison.OrdinalIgnoreCase)) step = 2;
            if (status.Contains("Shipped", StringComparison.OrdinalIgnoreCase)) step = 3;
            if (status.Contains("Delivered", StringComparison.OrdinalIgnoreCase)) step = 3;

            string subject = $"Update: Order #{order.OrderId} is {status}";
            string arrivalDate = DateTime.UtcNow.AddDays(5).ToString("dddd, MMMM dd");

            // Generate Dynamic Progress Bar
            string progressBarHtml = GenerateProgressBarHtml(step);

            var htmlContent = $@"
                {GetHeaderHtml(subject)}
                
                {progressBarHtml}

                <div style='padding: 20px; background-color: #f0f8ff; border-bottom: 2px solid #2874f0; text-align: center;'>
                    <h2 style='color: #2874f0; margin: 0; font-size: 20px;'>Status: {status}</h2>
                    <p style='color: #555; margin: 5px 0 0;'>Expected Delivery by <strong>{arrivalDate}</strong></p>
                </div>

                <div style='padding: 20px;'>
                    <p style='color: #333; font-size: 16px;'>Hi {order.OrderAddresses.FirstOrDefault()?.FirstName},</p>
                    <p style='color: #555; line-height: 1.5;'>
                        Good news! Your order has moved to the next stage. We will notify you when it is out for delivery.
                    </p>
                    <br/>
                    <h3 style='border-bottom: 1px solid #eee; padding-bottom: 10px; color: #333;'>Package Contents</h3>
                    {GetOrderItemsHtml(order)}
                </div>

                {GetFooterHtml()}";

            return await SendEmailHelper(customerEmail, subject, htmlContent);
        }


        private async Task<bool> SendEmailHelper(string toEmail, string subject, string htmlContent)
        {
            try
            {
                var client = new SendGridClient(_apiKey);
                var from = new EmailAddress(_fromEmail, _fromName);
                var to = new EmailAddress(toEmail);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, "Please enable HTML to view this email.", htmlContent);
                var response = await client.SendEmailAsync(msg);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"✅ Email '{subject}' sent to {toEmail}");
                    return true;
                }
                else
                {
                    var body = await response.Body.ReadAsStringAsync();
                    _logger.LogError($"❌ SendGrid Error: {response.StatusCode} - {body}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email.");
                return false;
            }
        }

        private string GenerateProgressBarHtml(int activeStep)
        {
            string activeColor = "#28a745";
            string inactiveColor = "#e0e0e0";
            string textColor = "#333333";

            string s1 = activeStep >= 1 ? activeColor : inactiveColor;
            string s2 = activeStep >= 2 ? activeColor : inactiveColor;
            string s3 = activeStep >= 3 ? activeColor : inactiveColor;

            return $@"
            <div style='padding: 20px; background-color: #ffffff; text-align: center;'>
                <table width='100%' cellpadding='0' cellspacing='0' style='max-width: 400px; margin: 0 auto;'>
                    <tr>
                        <td align='center' width='33%'>
                            <div style='width: 16px; height: 16px; border-radius: 50%; background-color: {s1}; margin: 0 auto;'></div>
                        </td>
                        <td align='center' width='33%'>
                            <div style='width: 16px; height: 16px; border-radius: 50%; background-color: {s2}; margin: 0 auto;'></div>
                        </td>
                        <td align='center' width='33%'>
                            <div style='width: 16px; height: 16px; border-radius: 50%; background-color: {s3}; margin: 0 auto;'></div>
                        </td>
                    </tr>
                    <tr>
                        <td align='center' style='padding-top:5px; font-size:12px; font-weight:bold; color:{textColor};'>Placed</td>
                        <td align='center' style='padding-top:5px; font-size:12px; font-weight:bold; color:{textColor};'>Packed</td>
                        <td align='center' style='padding-top:5px; font-size:12px; font-weight:bold; color:{textColor};'>Shipped</td>
                    </tr>
                    <tr>
                        <td colspan='3' style='padding-top:5px;'>
                            <div style='height: 4px; background: linear-gradient(to right, {s1} 15%, {s2} 50%, {s3} 85%); border-radius: 2px; margin-top: -25px; z-index: -1; position: relative; opacity: 0.5;'></div>
                        </td>
                    </tr>
                </table>
            </div>";
        }

        private string GetHeaderHtml(string title)
        {
            return $@"
            <!DOCTYPE html>
            <html>
            <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
                <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 10px rgba(0,0,0,0.1);'>
                    <div style='background-color: #2874f0; padding: 20px; text-align: center; color: white;'>
                        <h1 style='margin: 0; font-size: 24px;'>{title}</h1>
                    </div>";
        }

        private string GetFooterHtml()
        {
            return @"
                    <div style='padding: 20px; text-align: center; color: #999; font-size: 12px; background-color: #f9f9f9;'>
                        <p>© 2025 E-Commerce Shop. All rights reserved.</p>
                    </div>
                </div>
            </body>
            </html>";
        }

        private string GetOrderItemsHtml(OrderModel order)
        {
            var rows = "";
            if (order.OrderItems != null)
            {
                foreach (var item in order.OrderItems)
                {
                    rows += $@"<tr>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'>Product #{item.ProductId}</td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee; text-align:center;'>{item.Quantity}</td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee; text-align:right;'>₹{item.UnitPrice}</td>
                    </tr>";
                }
            }
            return $"<table width='100%' style='border-collapse:collapse; margin-top:10px;'>{rows}</table>";
        }
    }
}