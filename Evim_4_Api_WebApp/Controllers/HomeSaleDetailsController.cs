using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeSaleDetailsController : ControllerBase
    {
        private readonly IHomeSaleDetailService _homesaledetailservice;

        public HomeSaleDetailsController(IHomeSaleDetailService homeSaleDetailsService)
        {
            _homesaledetailservice = homeSaleDetailsService;

        }
        [HttpGet(Name = "HomeSaleDetails")]
        public async Task<ActionResult<IEnumerable<HomeSaleDetailDto>>> Get()
        {
            return Ok(await _homesaledetailservice.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<HomeSaleDetailDto>> Get(int id)
        {
            var homeSaleDetails = await _homesaledetailservice.Get(id);
            if (homeSaleDetails == null)
            {
                return NotFound();
            }
            return Ok(homeSaleDetails);
        }
        [HttpPost("Create")]
        public async Task<ActionResult<HomeSaleDetailDto>> Create([FromBody] HomeSaleDetailDto homeSaleDetails)
        {
            var createdHomeSaleDetails = await _homesaledetailservice.CreateAsync(homeSaleDetails);
            return CreatedAtAction(nameof(Get), new { id = createdHomeSaleDetails.HomeSaleDetailId }, createdHomeSaleDetails);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] HomeSaleDetailDto homeSaleDetails)
        {
            if (id != homeSaleDetails.HomeSaleDetailId)
            {
                return BadRequest("ID mismatch.");
            }
            var existingHomeSaleDetails = await _homesaledetailservice.Get(id);
            if (existingHomeSaleDetails == null)
            {
                return NotFound();
            }
            await _homesaledetailservice.UpdateAsync(homeSaleDetails);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] HomeSaleDetailDto homeSaleDetails)
        {
            var existingHomeSaleDetails = await _homesaledetailservice.Get(id);
            if (existingHomeSaleDetails == null)
            {
                return NotFound();
            }
            await _homesaledetailservice.Delete( id );
            return NoContent();
        }
    }
}
