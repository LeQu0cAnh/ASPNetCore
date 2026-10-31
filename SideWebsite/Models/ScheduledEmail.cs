using System.ComponentModel.DataAnnotations;

namespace SideWebsite.Models
{
    public class ScheduledEmail
    {
        public int Id { get; set; }

        [Required]
        public string RecipientsJson { get; set; } = "[]";

        [Required, StringLength(500)]
        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime ScheduledAt { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Sending, Sent, Failed

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? SentAt { get; set; }
        public DateTime? LastAttemptAt { get; set; }
        public int Attempts { get; set; }
        public string? LastError { get; set; }
    }
}
