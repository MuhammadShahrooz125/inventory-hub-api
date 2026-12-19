using System.ComponentModel.DataAnnotations;

namespace InventoryHub.Api.DAL.Model
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Name cannot be greater than 100 characters")]
        public string Name { get; set; } = "";


        [StringLength(500, ErrorMessage = "Description cannot be greater than 500 characters")]
        public string? Description { get; set; }


        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
