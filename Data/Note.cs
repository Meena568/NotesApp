
using System;
using System.ComponentModel.DataAnnotations;

namespace NotesApp.Data
{
    public enum NotePriority { Low = 0, Medium = 1, High = 2 }

    public class Note
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public NotePriority Priority { get; set; } = NotePriority.Medium;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
