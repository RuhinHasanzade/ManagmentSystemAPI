using ManagmentSystem.Business.Dtos.PositionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Services.Abstracttions
{
    public interface IPositionService
    {
        Task CreateAsync(PositionCreateDto dto);

        Task<List<PositionGetDto>> GetAll();

        Task<PositionGetDto> GetByIdAsync(int id);

        Task DeleteAsync(int id);

        Task UpdateAsync(PositionUpdateDto dto);


    }
}
