using Microsoft.EntityFrameworkCore;
using SideWebsite.Data;

namespace SideWebsite.Services
{
    public class NoteExpirationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NoteExpirationService> _logger;

        public NoteExpirationService(
            IServiceScopeFactory scopeFactory,
            ILogger<NoteExpirationService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DeleteExpiredNotesAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Lỗi khi dọn dẹp ghi chú hết hạn.");
                }

                try
                {
                    await Task.Delay(
                        TimeSpan.FromHours(24),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }

        private async Task DeleteExpiredNotesAsync(
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            // Ví dụ: ngày 08/11 sẽ dọn ghi chú ngày 01/11.
            var cutoffDate = DateTime.Today.AddDays(-7);

            var expiredNotes = await db.CalendarNoteMarkers
                .Where(m =>
                    m.NoteId != null &&
                    m.CalendarDate <= cutoffDate)
                .Select(m => m.Note!)
                .ToListAsync(cancellationToken);

            if (expiredNotes.Count == 0)
                return;

            // Chỉ xóa nội dung Note.
            // Quan hệ SetNull giữ lại dấu mốc Calendar.
            db.Notes.RemoveRange(expiredNotes);

            await db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Đã dọn {Count} ghi chú hết hạn.",
                expiredNotes.Count);
        }
    }
}