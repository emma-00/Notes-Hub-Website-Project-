using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace NoteHive.Models
{
    public class Note
    {
        public int Id { get; set; } // Primary key

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string? FilePath { get; set; } // now optional

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; } // Use decimal for money

        [NotMapped]
        public string FileExtension => Path.GetExtension(FilePath ?? string.Empty).ToLower();
    }
}
