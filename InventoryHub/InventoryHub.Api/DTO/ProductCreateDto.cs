using System.ComponentModel.DataAnnotations;

namespace InventoryHub.Api.DTO
{
    public class ProductCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = "";

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }


        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
    }
}
