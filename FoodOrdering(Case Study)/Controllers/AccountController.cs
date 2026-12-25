using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("user")]
    public class AccountController : ControllerBase
    {
        private readonly FoodDbContext database;
        private readonly IConfiguration appSettings;

        public AccountController(FoodDbContext dbContext, IConfiguration settings)
        {
            database = dbContext;
            appSettings = settings;
        }

        [HttpPost("signup")]
        public IActionResult Signup(RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(ResponseBuilder.Failure("Email and password are required"));
            }

            var existingAccount = database.Users.FirstOrDefault(u => u.Email == request.Email);
            if (existingAccount != null)
            {
                return BadRequest(ResponseBuilder.Failure("Email already registered"));
            }

            User account = new User();
            account.Name = request.Name;
            account.Email = request.Email;
            account.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
            account.Mobile = request.Mobile;

            database.Users.Add(account);
            database.SaveChanges();

            return Ok(ResponseBuilder.Success("Signup successful."));
        }

        [HttpPost("signin")]
        public IActionResult Signin(LoginRequest request)
        {
            var account = database.Users.FirstOrDefault(u => u.Email == request.Email);

            if (account == null || string.IsNullOrEmpty(request.Password)
                || !BCrypt.Net.BCrypt.Verify(request.Password, account.Password))
            {
                return Unauthorized(ResponseBuilder.Failure("Invalid email or password"));
            }

            string jwtToken = BuildJwt(account);
            return Ok(ResponseBuilder.Success(jwtToken));
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetProfile()
        {
            var account = FindCurrentAccount();
            if (account == null)
            {
                return NotFound(ResponseBuilder.Failure("User not found"));
            }

            // password is not sent back
            var payload = new { account.Name, account.Email, account.Mobile };
            return Ok(ResponseBuilder.Success(payload));
        }

        [Authorize]
        [HttpPut("mobile")]
        public IActionResult UpdateMobile(ChangeMobileRequest request)
        {
            var account = FindCurrentAccount();
            if (account == null)
            {
                return NotFound(ResponseBuilder.Failure("User not found"));
            }
            if (string.IsNullOrEmpty(request.Mobile))
            {
                return BadRequest(ResponseBuilder.Failure("Mobile number is required"));
            }

            account.Mobile = request.Mobile;
            database.SaveChanges();

            return Ok(ResponseBuilder.Success("Mobile updated."));
        }

        [Authorize]
        [HttpDelete]
        public IActionResult DeleteAccount()
        {
            var account = FindCurrentAccount();
            if (account == null)
            {
                return NotFound(ResponseBuilder.Failure("User not found"));
            }

            // delete orders of this user first, because of foreign key
            var userOrders = database.Orders.Where(o => o.Uid == account.Uid).ToList();
            foreach (var currentOrder in userOrders)
            {
                var orderLines = database.OrderDetails.Where(d => d.Oid == currentOrder.Oid).ToList();
                database.OrderDetails.RemoveRange(orderLines);
                database.SaveChanges();
                database.Orders.Remove(currentOrder);
                database.SaveChanges();
            }

            database.Users.Remove(account);
            database.SaveChanges();

            return Ok(ResponseBuilder.Success("Account deleted."));
        }

        private User FindCurrentAccount()
        {
            int userId = int.Parse(User.FindFirst("uid").Value);
            return database.Users.FirstOrDefault(u => u.Uid == userId);
        }

        private string BuildJwt(User account)
        {
            var tokenClaims = new[] { new Claim("uid", account.Uid.ToString()) };
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettings["Jwt:Key"]));
            var signingInfo = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: appSettings["Jwt:Issuer"],
                audience: appSettings["Jwt:Audience"],
                claims: tokenClaims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: signingInfo);

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
