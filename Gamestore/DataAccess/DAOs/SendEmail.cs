using System.Net.Mail;
using System.Net;

namespace DataAccess.DAOs
{
    public class SendEmail
    {
        public async Task SendEmailAsync(string toEmail, string subject, string otpCode)
        {
            string emailTemplate = @"
    <!DOCTYPE html>
    <html>
    <head>
        <meta charset='UTF-8'>
        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
        <title>OTP Verification</title>
        <style>
            body {
                font-family: Arial, sans-serif;
                background-color: #f4f4f4;
                margin: 0;
                padding: 0;
            }
            .container {
                max-width: 600px;
                margin: 20px auto;
                background: #ffffff;
                padding: 20px;
                border-radius: 10px;
                box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
                text-align: center;
            }
            .header {
                background: Pink;
                color: #ffffff;
                text-align: center;
                padding: 15px;
                border-radius: 10px 10px 0 0;
                font-size: 24px;
                font-weight: bold;
            }
            .content {
                padding: 20px;
                font-size: 16px;
                color: #333;
                line-height: 1.6;
            }
            .otp-code {
                font-size: 28px;
                font-weight: bold;
                color: #ff5722;
                background: #f8f9fa;
                display: inline-block;
                padding: 10px 20px;
                border-radius: 5px;
                margin: 20px 0;
                letter-spacing: 4px;
            }
            .footer {
                text-align: center;
                padding: 15px;
                font-size: 14px;
                color: #666;
            }
        </style>
    </head>
    <body>
        <div class='container'>
            <div class='header'>
                🔐 OTP Verification
            </div>
            <div class='content'>
                <p>Xin chào,</p>
                <p>Bạn đang yêu cầu xác minh bằng mã OTP. Dưới đây là mã của bạn:</p>
                <div class='otp-code'>{{OTP_CODE}}</div>
                <p>Vui lòng nhập mã này để hoàn tất quá trình xác minh.</p>
                <p>Nếu bạn không yêu cầu mã này, vui lòng bỏ qua email này.</p>
            </div>
            <div class='footer'>
                <p>&copy; 2025 Freelancia. All rights reserved.</p>
            </div>
        </div>
    </body>
    </html>";

            // Thay thế {{OTP_CODE}} bằng mã thực tế
            string emailBody = emailTemplate.Replace("{{OTP_CODE}}", otpCode);

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("luan251103@gmail.com", "fsue pzbn zvwe stfd"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("luan251103@gmail.com"),
                Subject = subject,
                Body = emailBody,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }

    }

}
