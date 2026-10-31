using System;
using System.ComponentModel.DataAnnotations;

namespace SideWebsite.Models
{
    public class CalendarNoteMarker
    {
        public int Id { get; set; }

        // Ngày gắn với ghi chú trên Calendar.
        public DateTime CalendarDate { get; set; }

        // Cho phép null để giữ dấu mốc sau khi Note hết hạn.
        public int? NoteId { get; set; }

        public Note? Note { get; set; }
    }
}