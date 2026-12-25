namespace FoodOrdering.Models
{
    public static class ResponseBuilder
    {
        public static ApiResponse Success(object payload)
        {
            return new ApiResponse { Status = "success", Data = payload, Error = null };
        }

        public static ApiResponse Failure(string message)
        {
            return new ApiResponse { Status = "error", Data = null, Error = message };
        }
    }
}
