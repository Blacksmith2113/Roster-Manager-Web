using System.ComponentModel.DataAnnotations;

namespace WebApp.Model {
    public class Unit {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 10000, ErrorMessage = "Points must be between 0 and 10000.")]
        public int Points { get; set; }

        public byte[]? Image { get; set; }

        [Required(ErrorMessage = "Select a category.")]
        public string? Category { get; set; }

        [StringLength(2000)]
        public string? Rules { get; set; }
    }
}
