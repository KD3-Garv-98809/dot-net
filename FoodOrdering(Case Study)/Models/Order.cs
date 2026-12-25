using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.Models
{
    public class Order
    {
        [Key]
        public int Oid { get; set; }
        public int Uid { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
