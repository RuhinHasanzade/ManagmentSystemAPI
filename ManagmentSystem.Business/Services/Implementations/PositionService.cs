using AutoMapper;
using ManagmentSystem.Business.Dtos.PositionDtos;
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
    internal class PositionService(IPositionRepository _repository , IMapper _mapper) : IPositionService
    {
        public async Task CreateAsync(PositionCreateDto dto)
        {
            var isExistPosition = await _repository.AnyEntityAsync(x=> x.Name == dto.Name);
            if (isExistPosition)
            {
                throw new AlreadyExistException("This Position Already Exist!");
            }

            var position = _mapper.Map<Position>(dto);

            await _repository.AddAsync(position);

            await _repository.SaveChangeAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var position = await _repository.GetByIdAsync(id);
            if(position is null)
            {
                throw new NotFoundException("This position not found");
            }

            _repository.Delete(position);

            await _repository.SaveChangeAsync();
        }

        public async Task<List<PositionGetDto>> GetAll()
        {
            var positions = await _repository.GetAll().Include(e=>e.Employees).ToListAsync();
            var responseDto = _mapper.Map<List<PositionGetDto>>(positions);

            return responseDto;
        }

        public async Task<PositionGetDto> GetByIdAsync(int id)
        {
            var position = await _repository.GetByIdAsync(id);
            if (position is null)
            {
                throw new NotFoundException("This position not found");
            }

            return _mapper.Map<PositionGetDto>(position);
        }

        public async Task UpdateAsync(PositionUpdateDto dto)
        {
            var position = await _repository.GetByIdAsync(dto.Id);
            if (position is null)
            {
                throw new NotFoundException("This position not found");
            }

            var isExistCategory = await _repository.AnyEntityAsync(x=>x.Name.ToLower() == dto.Name.ToLower() && x.Id != dto.Id);

            if (isExistCategory)
            {
                throw new AlreadyExistException();
            }

            position = _mapper.Map(dto, position);

            _repository.Update(position);
            await _repository.SaveChangeAsync();
        }
    }
}
