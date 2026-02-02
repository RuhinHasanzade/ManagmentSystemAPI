using ManagmentSystem.Business.Dtos.PositionDtos;
using ManagmentSystem.Business.Services.Abstracttions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ManagmentSystem.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController(IPositionService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllPosition()
        {
            var positions = await _service.GetAll();

            return Ok(positions);   
        }

        [HttpPost]
        public async Task<IActionResult> CreatePositions([FromBody]PositionCreateDto dto)
        {
           await _service.CreateAsync(dto);

            return Ok("Position Created");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPositionById([FromRoute]int id)
        {
            var position = await _service.GetByIdAsync(id);
            return Ok(position);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition([FromRoute] int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Deleted");
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePosition([FromBody]PositionUpdateDto dto)
        {
           await _service.UpdateAsync(dto);
            return Ok("Position updated!");
        }

    }
}
