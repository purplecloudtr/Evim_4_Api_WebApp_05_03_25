using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VarietiesController : ControllerBase
    {

        private readonly IVarietyService _varietyService;

        public VarietiesController(IVarietyService varietyService)
        {
            _varietyService = varietyService;

        }


        [HttpGet(Name = "Varities")]
        public async Task<ActionResult<IEnumerable<VarietyDto>>> Get()
        {
            return Ok(await _varietyService.GetAll());
        }
        
        
        [HttpGet("{id}")]
        public async Task<ActionResult<VarietyDto>> Get(int id)
        {
            var variety = await _varietyService.Get(id);
            if (variety == null)
            {
                return NotFound();
            }
            return Ok(variety);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<VarietyDto>> Create([FromBody] VarietyDto variety)
        {
            var createdVariety = await _varietyService.CreateAsync(variety);
            return CreatedAtAction(nameof(Get), new { id = createdVariety.VarietyId }, createdVariety);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] VarietyDto variety)
        {
            if (id != variety.VarietyId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingVariety = await _varietyService.Get(id);
            if (existingVariety == null)
            {
                return NotFound();
            }
            await _varietyService.UpdateAsync(variety);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingVariety = await _varietyService.Get(id);
            if (existingVariety == null)
            {
                return NotFound();
            }
            await _varietyService.Delete(id);
            return NoContent();
        }



    }
}
