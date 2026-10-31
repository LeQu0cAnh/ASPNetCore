using System.Net;
using System.Net.Mail;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SideWebsite.Data;
using SideWebsite.Models;

namespace SideWebsite.Services
{
    public class ScheduledEmailService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ScheduledEmailService> _logger;

        public ScheduledEmailService(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<ScheduledEmailService> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try { await ProcessDueEmailsAsync(stoppingToken); }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception ex) { _logger.LogError(ex, "Lỗi xử lý hàng đợi email đã lên lịch."); }

                try { await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken); }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            }
        }

        private async Task ProcessDueEmailsAsync(CancellationToken token)
        {
            // Mỗi lần chỉ xử lý một email để tránh hai tác vụ trong cùng tiến trình gửi trùng.
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var item = await db.ScheduledEmails
                .Where(x => x.Status == "Pending" && x.ScheduledAt <= DateTime.Now)
                .OrderBy(x => x.ScheduledAt)
                .FirstOrDefaultAsync(token);
            if (item == null) return;

            item.Status = "Sending";
            item.Attempts++;
            item.LastAttemptAt = DateTime.Now;
            await db.SaveChangesAsync(token);

            try
            {
                var password = _configuration["GmailSettings:AppPassword"];
                var sender = _configuration["GmailSettings:SenderEmail"] ?? "shinigami3003@gmail.com";
                if (string.IsNullOrWhiteSpace(password))
                    throw new InvalidOperationException("Chưa cấu hình GmailSettings:AppPassword trong User Secrets hoặc biến môi trường.");

                var recipients = JsonSerializer.Deserialize<List<string>>(item.RecipientsJson) ?? new();
                if (recipients.Count == 0) throw new InvalidOperationException("Email không có người nhận.");

                using var message = new MailMessage
                {
                    From = new MailAddress(sender, "Dạ hành giả", System.Text.Encoding.UTF8),
                    Subject = item.Subject,
                    Body = item.Body,
                    IsBodyHtml = false
                };
                foreach (var address in recipients) message.To.Add(new MailAddress(address));

                using var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(sender, password),
                    EnableSsl = true
                };
                await client.SendMailAsync(message, token);

                item.Status = "Sent";
                item.SentAt = DateTime.Now;
                item.LastError = null;
                await db.SaveChangesAsync(token);
                _logger.LogInformation("Đã gửi email lịch #{Id}.", item.Id);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Để lại trạng thái Sending nhằm tránh tự động gửi trùng khi không rõ SMTP đã nhận hay chưa.
                throw;
            }
            catch (Exception ex)
            {
                item.Status = "Failed";
                item.LastError = ex.Message;
                await db.SaveChangesAsync(token);
                _logger.LogError(ex, "Gửi email lịch #{Id} thất bại.", item.Id);
            }
        }
    }
}
