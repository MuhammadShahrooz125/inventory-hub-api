using System.ComponentModel.DataAnnotations;

namespace InventoryHub.Api.DTO
{
    public class CategoryUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";



        [StringLength(100)]
        public string? Description { get; set; }
    }
}
