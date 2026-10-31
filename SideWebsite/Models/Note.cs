using System;
using System.ComponentModel.DataAnnotations;

namespace SideWebsite.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Content { get; set; }

        public bool IsPinned { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Có giá trị nếu ghi chú được tạo từ Calendar.
        // Không cần gán thủ công; EF Core quản lý quan hệ này.
        public CalendarNoteMarker? CalendarMarker { get; set; }
    }
}