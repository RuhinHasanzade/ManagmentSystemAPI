using ManagmentSystem.Business.Dtos.EmployeeDtos;
using ManagmentSystem.Business.Services.Abstracttions;
using ManagmentSystem.Data.Repositories.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ManagmentSystem.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService _service ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employee = await _service.GetAllAsync();
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromForm]EmployeeCreateDto dto)
        {
            var employee =  await _service.AddAsync(dto);
            return Ok(employee);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromForm] EmployeeUpdateDto dto)
        {
            var employee = await _service.UpdateAsync(dto);
            return Ok(employee);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int id)
        {
            var employee = await _service.DeleteAsync(id);
            return Ok(employee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int id)
        {
            var employee = await _service.GetByIdAsync(id);
            return Ok(employee);
        }
    }
}
