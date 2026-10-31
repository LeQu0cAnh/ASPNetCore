using System;
using System.ComponentModel.DataAnnotations;

namespace SideWebsite.Models
{
    public class CalendarEvent
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Content { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public bool NotifyByEmail { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}