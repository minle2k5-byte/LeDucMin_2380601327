using System.Net;
using System.Net.Mail;

namespace QuanLySinhVien.Services;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public void SendOtp(string toEmail, string otp)
    {
        var fromEmail = _config["EmailSettings:FromEmail"];
        var appPassword = _config["EmailSettings:AppPassword"];

        var mail = new MailMessage();
        mail.From = new MailAddress(fromEmail!);
        mail.To.Add(toEmail);
        mail.Subject = "Mã OTP đặt lại mật khẩu";
        mail.Body = $"Mã OTP của bạn là: {otp}. Mã có hiệu lực trong 1 phút.";
        mail.IsBodyHtml = false;

        var smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
        smtp.EnableSsl = true;

        smtp.Send(mail);
    }
}