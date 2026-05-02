using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoviesApi.Entities
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Genre { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public int Year { get; set; }

        [StringLength(500)]
        public string MainActors { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        [Column(TypeName = "decimal(5,1)")]
        public decimal Rating { get; set; }

        // Вычисляемое свойство
        [NotMapped]
        public string DisplayInfo => $"{Title} ({Year}) — {Genre}";

        // Вычисляемое свойство
        [NotMapped]
        public string ShortDescription
        {
            get
            {
                if (string.IsNullOrEmpty(Description)) return "Описание отсутствует";
                return Description.Length > 100
                    ? Description.Substring(0, 100) + "..."
                    : Description;
            }
        }
    }
}