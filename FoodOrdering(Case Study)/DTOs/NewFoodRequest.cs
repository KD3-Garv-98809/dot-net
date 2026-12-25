using Microsoft.AspNetCore.Http;

namespace FoodOrdering.DTOs
{
    public class NewFoodRequest
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
    }
}
