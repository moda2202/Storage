using System.ComponentModel.DataAnnotations;

namespace Storage.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1,800)]
        public int Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Shelf { get; set; } = string.Empty;

        [Required]
        [Range(1,1000)]
        public int Count { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;


    }
}
