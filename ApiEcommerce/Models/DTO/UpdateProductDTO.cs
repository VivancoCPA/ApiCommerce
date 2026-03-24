
namespace ApiEcommerce.Models.DTO
{
    public class UpdateProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImgeUrl { get; set; }
        public string? ImgeUrlLocal { get; set; }
        public IFormFile? Image { get; set; }
        public string SKU { get; set; } = string.Empty;//PROD-001-BLK-M
        public int Stock { get; set; }
        public DateTime? UpdateDate { get; set; } = null;
        //relacion con category
        public int CategoryId { get; set; } //FK  
        
    }
}
