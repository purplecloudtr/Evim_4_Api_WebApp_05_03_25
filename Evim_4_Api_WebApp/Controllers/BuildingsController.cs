using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController : ControllerBase
    {
        private readonly IBuildingService _buildingService;
        
        public BuildingsController(IBuildingService buildingService )
        {
            _buildingService = buildingService;
      
        }

        [HttpGet(Name ="Buildings")]
        public async Task<ActionResult<IEnumerable<BuildingDto>>> Get()
        {
            return Ok(await _buildingService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingDto>> Get(int id)
        {
            var building = await _buildingService.Get(id);
            if (building == null)
            {
                return NotFound();
            }
            return Ok(building);
        }

       
        [HttpPost("Create")]
        public async Task<ActionResult<BuildingDto>> Create([FromBody] BuildingDto building)
        {

            var createdBuilding = await _buildingService.CreateAsync(building);
            return CreatedAtAction(nameof(Get), new { id = createdBuilding.BuildingId }, createdBuilding);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] BuildingDto building)
        {
            if (id != building.BuildingId)
            {
                return BadRequest("ID mismatch.");
            }

            var existingBuilding = await _buildingService.Get(id);
            if (existingBuilding == null)
            {
                return NotFound();
            }

            await _buildingService.UpdateAsync(building);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, [FromBody] BuildingDto building)
        {
            var existingBuilding = await _buildingService.Get(id);
            if (existingBuilding == null)
            {
                return NotFound();
            }
            await _buildingService.Delete(id);
            return NoContent();
        }



    }
}        
            




    

