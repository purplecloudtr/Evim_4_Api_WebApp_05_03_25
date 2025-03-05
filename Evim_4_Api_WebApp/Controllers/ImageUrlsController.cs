using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageUrlsController : ControllerBase
    {
        private readonly IImageUrlService _imageUrlService;

        public ImageUrlsController(IImageUrlService imageUrlService)
        {
            _imageUrlService = imageUrlService;

        }
        [HttpGet(Name = "İmageUrls")]
        public async Task<ActionResult<IEnumerable<ImageUrlDto>>> Get()
        {
            return Ok(await _imageUrlService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ImageUrlDto>> Get(int id)
        {
            var imageUrl = await _imageUrlService.Get(id);
            if (imageUrl == null)
            {
                return NotFound();
            }
            return Ok(imageUrl);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<ImageUrlDto>> Create([FromBody] ImageUrlDto imageUrl)
        {
            var createdImageUrl = await _imageUrlService.CreateAsync(imageUrl);
            return CreatedAtAction(nameof(Get), new { id = createdImageUrl.ImageId }, createdImageUrl);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] ImageUrlDto imageUrl)
        {
            if (id != imageUrl.ImageId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingImageUrl = await _imageUrlService.Get(id);
            if (existingImageUrl == null)
            {
                return NotFound();
            }
            await _imageUrlService.UpdateAsync(imageUrl);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] ImageUrlDto imageUrl)
        {
            var existingImageUrl = await _imageUrlService.Get(id);
            if (existingImageUrl == null)
            {
                return NotFound();
            }
            await _imageUrlService.Delete(id);
            return NoContent();
        }
    }
}
