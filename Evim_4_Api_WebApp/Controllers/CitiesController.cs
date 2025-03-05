using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CitiesController(ICityService cityService)
        {
            _cityService = cityService;

        }

        [HttpGet(Name = "Cities")]
        public async Task<ActionResult<IEnumerable<CityDto>>> Get()
        {
            return Ok(await _cityService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CityDto>> Get(int id)
        {
            var city = await _cityService.Get(id);
            if (city == null)
            {
                return NotFound();
            }
            return Ok(city);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<CityDto>> Create([FromBody] CityDto city)
        {
            var createdCity = await _cityService.CreateAsync(city);
            return CreatedAtAction(nameof(Get), new { id = createdCity.CityId }, createdCity);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CityDto city)
        {
            if (id != city.CityId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingCity = await _cityService.Get(id);
            if (existingCity == null)
            {
                return NotFound();
            }
            await _cityService.UpdateAsync(city);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] CityDto city)
        {
            var existingCity = await _cityService.Get(id);
            if (existingCity == null)
            {
                return NotFound();
            }
            await _cityService.Delete(id);
            return NoContent();
        }
    }
}
