using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.Models
{
    public class OrderDetail
    {
        [Key]
        public int OdId { get; set; }
        public int Oid { get; set; }
        public int Fid { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
