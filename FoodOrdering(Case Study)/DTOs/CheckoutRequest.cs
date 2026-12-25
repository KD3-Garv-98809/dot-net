namespace FoodOrdering.DTOs
{
    public class CheckoutRequest
    {
        public List<CartLineRequest> CartItems { get; set; }
    }
}
