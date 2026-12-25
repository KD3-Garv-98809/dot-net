using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("order")]
    [Authorize]
    public class CartOrderController : ControllerBase
    {
        private readonly FoodDbContext database;

        public CartOrderController(FoodDbContext dbContext)
        {
            database = dbContext;
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutRequest request)
        {
            if (request.CartItems == null || request.CartItems.Count == 0)
            {
                return BadRequest(ResponseBuilder.Failure("Cart is empty"));
            }

            int userId = int.Parse(User.FindFirst("uid").Value);
            if (!database.Users.Any(u => u.Uid == userId))
            {
                return NotFound(ResponseBuilder.Failure("User not found"));
            }

            // total is calculated here from database price, not taken from client
            decimal grandTotal = 0;
            List<OrderDetail> orderLines = new List<OrderDetail>();

            foreach (var cartItem in request.CartItems)
            {
                var dish = database.Food.FirstOrDefault(f => f.Fid == cartItem.Fid);
                if (dish == null)
                {
                    return BadRequest(ResponseBuilder.Failure("Food not found with id " + cartItem.Fid));
                }
                if (cartItem.Quantity <= 0)
                {
                    return BadRequest(ResponseBuilder.Failure("Quantity must be more than 0"));
                }

                OrderDetail orderLine = new OrderDetail();
                orderLine.Fid = dish.Fid;
                orderLine.Quantity = cartItem.Quantity;
                orderLine.Price = dish.Price;
                orderLines.Add(orderLine);

                grandTotal = grandTotal + dish.Price * cartItem.Quantity;
            }

            // transaction: order and its items are saved together or not at all
            using var dbTransaction = database.Database.BeginTransaction();

            Order currentOrder = new Order();
            currentOrder.Uid = userId;
            currentOrder.TotalAmount = grandTotal;
            currentOrder.OrderDate = DateTime.Now;

            database.Orders.Add(currentOrder);
            database.SaveChanges();   // Oid is generated here

            foreach (var orderLine in orderLines)
            {
                orderLine.Oid = currentOrder.Oid;
                database.OrderDetails.Add(orderLine);
            }
            database.SaveChanges();
            dbTransaction.Commit();

            return Ok(ResponseBuilder.Success(currentOrder));
        }

        [HttpGet]
        public IActionResult GetMyOrders()
        {
            int userId = int.Parse(User.FindFirst("uid").Value);
            var userOrders = database.Orders.Where(o => o.Uid == userId).ToList();
            // each order is returned along with the food items in it
            var history = userOrders.Select(o => new
            {
                o.Oid,
                o.OrderDate,
                o.TotalAmount,
                Items = (from line in database.OrderDetails
                         join dish in database.Food on line.Fid equals dish.Fid
                         where line.Oid == o.Oid
                         select new { dish.Name, line.Quantity, line.Price }).ToList()
            }).ToList();

            return Ok(ResponseBuilder.Success(history));
        }
    }
}
