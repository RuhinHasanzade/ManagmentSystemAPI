using ManagmentSystem.Business.Dtos.EmployeeDtos;
using ManagmentSystem.Business.Dtos.ResultDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Services.Abstracttions
{
    public interface IEmployeeService
    {
        Task<ResultDto> AddAsync(EmployeeCreateDto dto);

        Task<ResultDto> UpdateAsync(EmployeeUpdateDto dto);

        Task<ResultDto> DeleteAsync(int id);
        Task<ResultDto<List<EmployeeGetDto>>> GetAllAsync();
        Task<ResultDto<EmployeeGetDto>> GetByIdAsync(int id);
    }
}
