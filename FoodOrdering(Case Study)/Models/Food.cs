using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.Models
{
    public class Food
    {
        [Key]
        public int Fid { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImageFilename { get; set; }
    }
}
