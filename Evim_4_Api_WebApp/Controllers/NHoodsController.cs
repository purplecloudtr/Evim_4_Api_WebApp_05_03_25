using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NHoodsController : ControllerBase
    {
        private readonly INHoodService _nHoodService;

        public NHoodsController(INHoodService nHoodService)
        {
            _nHoodService = nHoodService;

        }
        [HttpGet(Name = "Nhoods")]
        public async Task<ActionResult<IEnumerable<NHoodDto>>> Get()
        {
            return Ok(await _nHoodService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<NHoodDto>> Get(int id)
        {
            var nHood = await _nHoodService.Get(id);
            if (nHood == null)
            {
                return NotFound();
            }
            return Ok(nHood);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<NHoodDto>> Create([FromBody] NHoodDto nHood)
        {
            var createdNHood = await _nHoodService.CreateAsync(nHood);
            return CreatedAtAction(nameof(Get), new { id = createdNHood.NHoodId }, createdNHood);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] NHoodDto nHood)
        {
            if (id != nHood.NHoodId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingNHood = await _nHoodService.Get(id);
            if (existingNHood == null)
            {
                return NotFound();
            }
            await _nHoodService.UpdateAsync(nHood);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingNHood = await _nHoodService.Get(id);
            if (existingNHood == null)
            {
                return NotFound();
            }
            await _nHoodService.Delete(id);
            return NoContent();
        }

    }
}
