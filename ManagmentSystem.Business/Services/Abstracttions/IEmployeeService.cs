using ManagmentSystem.Business.Dtos.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Services.Abstracttions
{
    internal interface IEmployeeService
    {
        Task AddAsyns(EmployeeCreateDto dto);

        Task UpdateAsync(EmployeeUpdateDto dto);

        Task DeleteAsync(int id);
        Task<List<EmployeeGetDto>> GetAllAsync();
        Task<EmployeeGetDto> GetByIdAsync(int id);
    }
}
