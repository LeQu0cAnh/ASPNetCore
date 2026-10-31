using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SideWebsite.Models;
using Microsoft.EntityFrameworkCore;
using SideWebsite.Data;
using System.Globalization;
using System.Text.Json;
using System.Net.Mail;

namespace SideWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Calendar()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarNotes()
        {
            var markers = await _db.CalendarNoteMarkers
                .AsNoTracking()
                .Include(m => m.Note)
                .Select(m => new
                {
                    id = m.Id,
                    date = m.CalendarDate,
                    noteId = m.NoteId,
                    title = m.Note != null ? m.Note.Title : null,
                    content = m.Note != null ? m.Note.Content : null
                })
                .ToListAsync();

            return Json(markers.Select(m => new
            {
                m.id,
                date = m.date.ToString("yyyy-MM-dd"),
                m.noteId,
                m.title,
                m.content
            }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCalendarNote(
            int? markerId,
            string date,
            string title,
            string? content)
        {
            title = title?.Trim() ?? string.Empty;
            content = content?.Trim();

            if (string.IsNullOrWhiteSpace(title))
                return BadRequest(new { message = "Vui lòng nhập tên ghi chú." });

            if (title.Length > 200)
                return BadRequest(new { message = "Tên ghi chú không được vượt quá 200 ký tự." });

            if (!DateTime.TryParseExact(
                date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var calendarDate))
            {
                return BadRequest(new { message = "Ngày ghi chú không hợp lệ." });
            }

            CalendarNoteMarker? marker = null;

            if (markerId.HasValue)
            {
                marker = await _db.CalendarNoteMarkers
                    .Include(m => m.Note)
                    .FirstOrDefaultAsync(m => m.Id == markerId.Value);

                if (marker == null)
                    return NotFound(new { message = "Không tìm thấy ghi chú." });
            }

            // Không tìm ghi chú theo ngày: một ngày có thể có nhiều ghi chú.
            // Không có markerId nghĩa là tạo mới; có markerId nghĩa là cập nhật.
            if (marker == null || marker.Note == null)
            {
                var note = new Note
                {
                    Title = title,
                    Content = string.IsNullOrWhiteSpace(content) ? null : content,
                    IsPinned = false,
                    CreatedAt = DateTime.Now
                };

                if (marker == null)
                {
                    marker = new CalendarNoteMarker
                    {
                        CalendarDate = calendarDate.Date,
                        Note = note
                    };

                    _db.CalendarNoteMarkers.Add(marker);
                }
                else
                {
                    marker.Note = note;
                    _db.Notes.Add(note);
                }
            }
            else
            {
                marker.Note.Title = title;
                marker.Note.Content = string.IsNullOrWhiteSpace(content) ? null : content;
                marker.Note.UpdatedAt = DateTime.Now;
            }

            await _db.SaveChangesAsync();

            return Json(new
            {
                success = true,
                markerId = marker.Id,
                message = "Đã lưu ghi chú thành công."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarNoteAjax(int markerId)
        {
            var marker = await _db.CalendarNoteMarkers
                .Include(m => m.Note)
                .FirstOrDefaultAsync(m => m.Id == markerId);

            if (marker == null)
                return NotFound(new { message = "Không tìm thấy ghi chú." });

            if (marker.Note != null)
                _db.Notes.Remove(marker.Note);

            _db.CalendarNoteMarkers.Remove(marker);

            await _db.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Đã xóa ghi chú thành công."
            });
        }


        // ==========================
        // CRUD SỰ KIỆN LỊCH TRÌNH
        // ==========================

        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            var rows = await _db.CalendarEvents
                .AsNoTracking()
                .OrderBy(e => e.StartTime)
                .Select(e => new
                {
                    e.Id,
                    e.StartTime,
                    e.EndTime,
                    e.Title,
                    e.Content,
                    e.NotifyByEmail
                })
                .ToListAsync();

            return Json(rows.Select(e => new
            {
                id = e.Id,
                date = e.StartTime.ToString("yyyy-MM-dd"),
                title = e.Title,
                content = e.Content,
                startTime = e.StartTime.ToString("HH:mm"),
                endTime = e.EndTime.HasValue ? e.EndTime.Value.ToString("HH:mm") : null,
                notifyByEmail = e.NotifyByEmail
            }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCalendarEvent(
            int? eventId, string date, string title, string? content,
            string startTime, string? endTime, bool notifyByEmail = false)
        {
            title = title?.Trim() ?? string.Empty;
            content = content?.Trim();

            if (string.IsNullOrWhiteSpace(title))
                return BadRequest(new { success = false, message = "Vui lòng nhập tên sự kiện." });
            if (title.Length > 200)
                return BadRequest(new { success = false, message = "Tên sự kiện không được vượt quá 200 ký tự." });
            if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var calendarDate))
                return BadRequest(new { success = false, message = "Ngày sự kiện không hợp lệ." });
            if (!TimeSpan.TryParseExact(startTime, @"hh\:mm", CultureInfo.InvariantCulture, out var start))
                return BadRequest(new { success = false, message = "Giờ bắt đầu không hợp lệ." });

            DateTime? endDateTime = null;
            if (!string.IsNullOrWhiteSpace(endTime))
            {
                if (!TimeSpan.TryParseExact(endTime, @"hh\:mm", CultureInfo.InvariantCulture, out var end))
                    return BadRequest(new { success = false, message = "Giờ kết thúc không hợp lệ." });
                endDateTime = calendarDate.Date.Add(end);
                if (endDateTime <= calendarDate.Date.Add(start))
                    return BadRequest(new { success = false, message = "Giờ kết thúc phải sau giờ bắt đầu." });
            }

            CalendarEvent item;
            if (eventId.HasValue)
            {
                item = await _db.CalendarEvents.FirstOrDefaultAsync(e => e.Id == eventId.Value);
                if (item == null)
                    return NotFound(new { success = false, message = "Không tìm thấy sự kiện." });
            }
            else
            {
                item = new CalendarEvent();
                _db.CalendarEvents.Add(item);
            }

            item.Title = title;
            item.Content = string.IsNullOrWhiteSpace(content) ? null : content;
            item.StartTime = calendarDate.Date.Add(start);
            item.EndTime = endDateTime;
            item.NotifyByEmail = notifyByEmail;

            await _db.SaveChangesAsync();
            return Json(new { success = true, eventId = item.Id, message = "Đã lưu sự kiện thành công." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarEvent(int eventId)
        {
            var item = await _db.CalendarEvents.FirstOrDefaultAsync(e => e.Id == eventId);
            if (item == null)
                return NotFound(new { success = false, message = "Không tìm thấy sự kiện." });

            _db.CalendarEvents.Remove(item);
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Đã xóa sự kiện thành công." });
        }

        // Lưu email vào hàng đợi; tuyệt đối không gửi ngay tại request này.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCalendarEmail(string recipients, string subject, string content, string? sendTime)
        {
            List<string>? emailList;
            try { emailList = JsonSerializer.Deserialize<List<string>>(recipients); }
            catch { emailList = null; }

            if (emailList == null || emailList.Count == 0)
                return BadRequest(new { success = false, message = "Danh sách người nhận không hợp lệ." });

            emailList = emailList.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            try
            {
                foreach (var address in emailList) _ = new MailAddress(address);
            }
            catch (FormatException)
            {
                return BadRequest(new { success = false, message = "Có địa chỉ email không hợp lệ." });
            }

            if (string.IsNullOrWhiteSpace(subject))
                return BadRequest(new { success = false, message = "Tiêu đề email không được để trống." });

            if (!DateTime.TryParseExact(sendTime, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var scheduledLocal))
                return BadRequest(new { success = false, message = "Vui lòng chọn ngày và giờ gửi hợp lệ." });

            if (scheduledLocal <= DateTime.Now)
                return BadRequest(new { success = false, message = "Thời gian gửi phải ở tương lai." });

            var scheduled = new ScheduledEmail
            {
                RecipientsJson = JsonSerializer.Serialize(emailList),
                Subject = subject.Trim(),
                Body = content ?? string.Empty,
                ScheduledAt = scheduledLocal,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _db.ScheduledEmails.Add(scheduled);
            await _db.SaveChangesAsync();
            return Json(new { success = true, scheduledEmailId = scheduled.Id, message = $"Đã lên lịch gửi email lúc {scheduledLocal:dd/MM/yyyy HH:mm}." });
        }

        public async Task<IActionResult> Note()
        {
            var notes = await _db.Notes
                .AsNoTracking()
                .Include(n => n.CalendarMarker)
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notes);
        }

        public IActionResult Groupevent() => View();
        public IActionResult Moment() => View();
        public IActionResult Meme() => View();
        public IActionResult Wiki() => View();
        public IActionResult Profile() => View();
        public IActionResult Memmory() => View();
        public IActionResult Setting() => View();
        public IActionResult Game() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNote(string title, string? content)
        {
            title = title?.Trim() ?? string.Empty;
            content = content?.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["NoteError"] = "Vui lòng nhập tên ghi chú.";
                return RedirectToAction(nameof(Note));
            }

            if (title.Length > 200)
            {
                TempData["NoteError"] = "Tên ghi chú không được vượt quá 200 ký tự.";
                return RedirectToAction(nameof(Note));
            }

            var note = new Note
            {
                Title = title,
                Content = string.IsNullOrWhiteSpace(content) ? null : content,
                IsPinned = false,
                CreatedAt = DateTime.Now
            };

            _db.Notes.Add(note);
            await _db.SaveChangesAsync();

            TempData["NoteSuccess"] = "Đã thêm ghi chú thành công.";
            return RedirectToAction(nameof(Note));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var note = await _db.Notes
                .Include(n => n.CalendarMarker)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (note == null)
                return NotFound();

            if (note.CalendarMarker != null)
            {
                _db.CalendarNoteMarkers.Remove(note.CalendarMarker);
            }

            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Note));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarNote(int id)
        {
            var marker = await _db.CalendarNoteMarkers
                .Include(m => m.Note)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (marker == null)
                return NotFound();

            if (marker.Note != null)
            {
                _db.Notes.Remove(marker.Note);
            }

            _db.CalendarNoteMarkers.Remove(marker);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Calendar));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePin(int id)
        {
            var note = await _db.Notes
                .FirstOrDefaultAsync(n => n.Id == id);

            if (note == null)
                return NotFound();

            note.IsPinned = !note.IsPinned;
            note.UpdatedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Note));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateNote(int id, string title, string? content)
        {
            var note = await _db.Notes
                .FirstOrDefaultAsync(n => n.Id == id);

            if (note == null)
                return NotFound();

            title = title?.Trim() ?? string.Empty;
            content = content?.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["NoteError"] = "Tên ghi chú không được để trống.";
                return RedirectToAction(nameof(Note));
            }

            if (title.Length > 200)
            {
                TempData["NoteError"] = "Tên ghi chú không được vượt quá 200 ký tự.";
                return RedirectToAction(nameof(Note));
            }

            note.Title = title;
            note.Content = string.IsNullOrWhiteSpace(content) ? null : content;
            note.UpdatedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            TempData["NoteSuccess"] = "Đã cập nhật ghi chú thành công.";
            return RedirectToAction(nameof(Note));
        }
    }
}