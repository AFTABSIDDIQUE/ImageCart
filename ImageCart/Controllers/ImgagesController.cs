using ImageCart.Data;
using ImageCart.DTO;
using ImageCart.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImageCart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImgagesController : ControllerBase
    {
        ApplicationDbContext db;
        IImageCart service;
        public ImgagesController(IImageCart service,ApplicationDbContext db)
        {
            this.service = service;
            this.db = db;
        }

        [HttpPost]
        [Route("AddImages")]
        public IActionResult AddImage([FromForm] AddImageDTO img)
        {
            if (ModelState.IsValid)
            {
                service.AddImage(img);
                return Ok("Image Added Successfully");
            }
            return BadRequest(ModelState);
        }

        [HttpGet]
        [Route("FetchImages")]
        public IActionResult GetAllImages()
        {
            var data = service.GetAllImages();
            if (data.Count > 0)
            {
                return Ok(data);
            }
            return NotFound("No Images Found");
        }

        [HttpDelete("delete-multiple")]
        public IActionResult DeleteMultiple([FromBody] List<int> imageIds)
        {
            if (imageIds == null || !imageIds.Any())
            {
                return BadRequest("No IDs provided.");
            }

            var itemsToDelete = db.Images
                .Where(img => imageIds.Contains(img.ImageId))
                .ToList();

            if (!itemsToDelete.Any())
            {
                return NotFound("No matching images found.");
            }

            itemsToDelete.ForEach(img => img.isDeleted = 1); // Mark as deleted
            db.SaveChanges();

            return Ok(new { message = $"{itemsToDelete.Count} images deleted successfully." });
        }
    }
}

