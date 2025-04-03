using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SituationsController : ControllerBase
    {
        private readonly ISituationService _situationService;

        public SituationsController(ISituationService situationService)
        {
            _situationService = situationService;

        }
        [HttpGet(Name = "Situations")]
        public async Task<ActionResult<IEnumerable<SituationDto>>> Get()
        {
            return Ok(await _situationService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SituationDto>> Get(int id)
        {
            var situation = await _situationService.Get(id);
            if (situation == null)
            {
                return NotFound();
            }
            return Ok(situation);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<SituationDto>> Create([FromBody] SituationDto situation)
        {
            var createdSituation = await _situationService.CreateAsync(situation);
            return CreatedAtAction(nameof(Get), new
            {
                id = createdSituation.SituationId
            }, createdSituation);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SituationDto situation)
        {
            if (id != situation.SituationId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingSituation = await _situationService.Get(id);
            if (existingSituation == null)
            {
                return NotFound();
            }
            await _situationService.UpdateAsync(situation);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingSituation = await _situationService.Get(id);
            if (existingSituation == null)
            {
                return NotFound();
            }
            await _situationService.Delete(id);
            return NoContent();
        }
    }
}
