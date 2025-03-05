using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeSalesController : ControllerBase
    {
        private readonly IHomeSaleService _homeSaleService;

        public HomeSalesController(IHomeSaleService homeSaleService)
        {
            _homeSaleService = homeSaleService;

        }
        [HttpGet(Name = "HomeSales")]
        public async Task<ActionResult<IEnumerable<HomeSaleDto>>> Get()
        {
            return Ok(await _homeSaleService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<HomeSaleDto>> Get(int id)
        {
            var homeSale = await _homeSaleService.Get(id);
            if (homeSale == null)
            {
                return NotFound();
            }
            return Ok(homeSale);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<HomeSaleDto>> Create([FromBody] HomeSaleDto homeSale)
        {
            var createdHomeSale = await _homeSaleService.CreateAsync(homeSale);
            return CreatedAtAction(nameof(Get), new { id = createdHomeSale.HomeSaleId }, createdHomeSale);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] HomeSaleDto homeSale)
        {
            if (id != homeSale.HomeSaleId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingHomeSale = await _homeSaleService.Get(id);
            if (existingHomeSale == null)
            {
                return NotFound();
            }
            await _homeSaleService.UpdateAsync(homeSale);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] HomeSaleDto homeSale)
        {
            var existingHomeSale = await _homeSaleService.Get(id);
            if (existingHomeSale == null)
            {
                return NotFound();
            }
            await _homeSaleService.Delete(id);
            return NoContent();
        }
    }
}
