using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("food")]
    public class MenuController : ControllerBase
    {
        private readonly FoodDbContext database;
        private readonly IWebHostEnvironment hostEnv;

        public MenuController(FoodDbContext dbContext, IWebHostEnvironment hostEnvironment)
        {
            database = dbContext;
            hostEnv = hostEnvironment;
        }

        // note: there is no admin role, so any logged in user can add food
        [Authorize]
        [HttpPost]
        public IActionResult AddFood([FromForm] NewFoodRequest request)
        {
            if (string.IsNullOrEmpty(request.Name) || request.Price <= 0)
            {
                return BadRequest(ResponseBuilder.Failure("Name and valid price are required"));
            }

            string savedImageName = null;

            if (request.Image != null)
            {
                string fileType = Path.GetExtension(request.Image.FileName).ToLower();
                if (fileType != ".jpg" && fileType != ".jpeg" && fileType != ".png")
                {
                    return BadRequest(ResponseBuilder.Failure("Only jpg and png images are allowed"));
                }

                // new name, so two images with same name don't replace each other
                savedImageName = Guid.NewGuid().ToString() + fileType;

                string imageFolder = Path.Combine(hostEnv.ContentRootPath, "wwwroot", "foodImages");
                Directory.CreateDirectory(imageFolder);

                using (var fileStream = new FileStream(Path.Combine(imageFolder, savedImageName), FileMode.Create))
                {
                    request.Image.CopyTo(fileStream);
                }
            }

            Food dish = new Food();
            dish.Name = request.Name;
            dish.Price = request.Price;
            dish.Description = request.Description;
            dish.ImageFilename = savedImageName;

            database.Food.Add(dish);
            database.SaveChanges();

            return Ok(ResponseBuilder.Success(dish));
        }

        [AllowAnonymous]
        [HttpGet("menu")]
        public IActionResult GetMenu()
        {
            var menuItems = database.Food.ToList();
            return Ok(ResponseBuilder.Success(menuItems));
        }
    }
}
