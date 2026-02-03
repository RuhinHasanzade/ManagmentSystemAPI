using AutoMapper;
using Azure.Core.GeoJson;
using ManagmentSystem.Business.Dtos.EmployeeDtos;
using ManagmentSystem.Business.Dtos.ResultDtos;
using ManagmentSystem.Business.Exceptions;
using ManagmentSystem.Business.Services.Abstracttions;
using ManagmentSystem.Core.Entities;
using ManagmentSystem.Data.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Services.Implementations
{
    internal class EmployeeService(IEmployeeRepository _repository , IMapper _mapper , ICloudinaryService _cloudinary) : IEmployeeService
    {
        public async Task<ResultDto> AddAsync(EmployeeCreateDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);

            var imgPath = await _cloudinary.FileCreateAsync(dto.Image);

            employee.ImagePath = imgPath;

            await _repository.AddAsync(employee);
            await _repository.SaveChangeAsync();

            return new("Created");
        }

        public async Task<ResultDto> DeleteAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if(employee == null)
            {
                throw new NotFoundException("Employee not found");
            }

             _repository.Delete(employee);
             await _repository.SaveChangeAsync();

            await _cloudinary.FileDeleteAsync(employee.ImagePath);

            return new("Deleted");
        }

        public async Task<ResultDto<List<EmployeeGetDto>>> GetAllAsync()
        {
            var employees =  await _repository.GetAll().Include(p=> p.Position).ToListAsync();

            var responseEmploye = _mapper.Map<List<EmployeeGetDto>>(employees);

            return new(responseEmploye);
        }

        public async Task<ResultDto<EmployeeGetDto>> GetByIdAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                throw new NotFoundException("Employee not found");
            }

            var responseEmplo = _mapper.Map<EmployeeGetDto>(employee);

            return new(responseEmplo);
        }

        public async Task<ResultDto> UpdateAsync(EmployeeUpdateDto dto)
        {
            var employee = await _repository.GetByIdAsync(dto.Id);

            if (employee == null)
            {
                throw new NotFoundException("Employee not found");
            }

            employee = _mapper.Map(dto, employee);


            if (dto.Image is not null)
            {
                await _cloudinary.FileDeleteAsync(employee.ImagePath);
                var newImgPath = await _cloudinary.FileCreateAsync(dto.Image);

                employee.ImagePath = newImgPath;
            }


            _repository.Update(employee);
            await _repository.SaveChangeAsync();

            return new("Updated");
        }
    }
}
