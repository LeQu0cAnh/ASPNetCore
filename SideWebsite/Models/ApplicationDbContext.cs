using Microsoft.EntityFrameworkCore;
using SideWebsite.Models;

namespace SideWebsite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Note> Notes => Set<Note>();

        public DbSet<CalendarNoteMarker> CalendarNoteMarkers
            => Set<CalendarNoteMarker>();

        public DbSet<CalendarEvent> CalendarEvents
            => Set<CalendarEvent>();

        public DbSet<ScheduledEmail> ScheduledEmails
            => Set<ScheduledEmail>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Note>()
                .HasOne(n => n.CalendarMarker)
                .WithOne(m => m.Note)
                .HasForeignKey<CalendarNoteMarker>(
                    m => m.NoteId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CalendarNoteMarker>()
                .HasIndex(m => m.NoteId)
                .IsUnique();
        }
    }
}