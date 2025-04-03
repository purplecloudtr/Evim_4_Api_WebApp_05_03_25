using Evim_4_Api_WebApp.DTOs;
using Evim_4_Api_WebApp.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Evim_4_Api_WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeListsController : ControllerBase
    {
        private readonly IHomeListService _homeListService;

        public HomeListsController(IHomeListService homeListService)
        {
            _homeListService = homeListService;

        }


        [HttpGet("PublicInfo")]
        public IActionResult PublicInfo()
        {
            return Ok("Bu herkese açık bir bilgidir.");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("AdminInfo")]
        public IActionResult AdminInfo()
        {
            return Ok("Bu sadece Admin rolüne sahip kullanıcılar içindir.");
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("ManagerInfo")]
        public IActionResult ManagerInfo()
        {
            return Ok("Bu sadece Manager rolüne sahip kullanıcılar içindir.");
        }


        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> Get()
        {
            var list = await _homeListService.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HomeListDto>> GetById(int id)
        {
            // Service'den ilişkisel verileri çek
            var homeListDto = await _homeListService.GetByIdAsync(id);

            if (homeListDto == null)
            {
                return NotFound(); // Eğer kayıt bulunamazsa 404 hatası döndür
            }

            return Ok(homeListDto); // JSON formatında veriyi döndür
        }




        [HttpPost("create")]

        [AllowAnonymous]
        public async Task<ActionResult> Create([FromBody] HomeListDto homeList)
        {
            var createdHomeList = await _homeListService.CreateAsync(homeList);
            return CreatedAtAction(nameof(Get), new
            {
                id = createdHomeList.HomeId
            }, createdHomeList);
        }



        [HttpPost("add")]
        [AllowAnonymous]
        public async Task<ActionResult> Add([FromBody] HomeListDto homeList)

        {
            await _homeListService.Add(homeList);
            return CreatedAtAction(nameof(Get), new
            {
                id = homeList.HomeId
            }, homeList);
        }



        [HttpPut]
        [AllowAnonymous]
        public async Task<ActionResult> Update([FromBody] HomeListDto homeList)
        {

            await _homeListService.UpdateAsync(homeList);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult> Delete(int id)
        {
            var existingHomeList = await _homeListService.GetByIdAsync(id);
            if (existingHomeList == null)
            {
                return NotFound(id);
            }
            await _homeListService.DeleteAsync(existingHomeList);
            return NoContent();
        }





    }
}

