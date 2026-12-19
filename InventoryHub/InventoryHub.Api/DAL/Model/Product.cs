using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryHub.Api.DAL.Model
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage ="Name cannot be greater than 100 characters")]
        public string Name { get; set; } = "";


        [Required]
        [StringLength(50, ErrorMessage = "SKU must be less than 50 characters")]
        public string SKU { get; set; } = "";

        [Column(TypeName ="decimal(18,2)")]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }


    }
}
