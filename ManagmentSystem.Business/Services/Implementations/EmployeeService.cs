using AutoMapper;
using ManagmentSystem.Business.Dtos.EmployeeDtos;
using ManagmentSystem.Business.Services.Abstracttions;
using ManagmentSystem.Core.Entities;
using ManagmentSystem.Data.Repositories.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Services.Implementations
{
    internal class EmployeeService(IEmployeeRepository _repository , IMapper _mapper) : IEmployeeService
    {
        public async Task AddAsyns(EmployeeCreateDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            await _repository.AddAsync(employee);
            await _repository.SaveChangeAsync();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<EmployeeGetDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeGetDto> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(EmployeeUpdateDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
