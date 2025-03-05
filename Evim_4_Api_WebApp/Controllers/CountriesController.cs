using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;

        }
        [HttpGet(Name = "Countries")]
        public async Task<ActionResult<IEnumerable<CountryDto>>> Get()
        {
            return Ok(await _countryService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDto>> Get(int id)
        {
            var country = await _countryService.Get(id);
            if (country == null)
            {
                return NotFound();
            }
            return Ok(country);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<CountryDto>> Create([FromBody] CountryDto country)
        {
            var createdCountry = await _countryService.CreateAsync(country);
            return CreatedAtAction(nameof(Get), new { id = createdCountry.CountryId }, createdCountry);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CountryDto country)
        {
            if (id != country.CountryId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingCountry = await _countryService.Get(id);
            if (existingCountry == null)
            {
                return NotFound();
            }
            await _countryService.UpdateAsync(country);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] CountryDto country)
        {
            var existingCountry = await _countryService.Get(id);
            if (existingCountry == null)
            {
                return NotFound();
            }
            await _countryService.Delete(id);
            return NoContent();
        }
    }
}
