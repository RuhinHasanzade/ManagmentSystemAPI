using AutoMapper;
using ManagmentSystem.Business.Dtos.PositionDtos;
using ManagmentSystem.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Profiles
{
    internal class PositionProfile : Profile
    {
        public PositionProfile()
        {
            CreateMap<Position, PositionGetDto>().ReverseMap();
            CreateMap<Position, PositionCreateDto>().ReverseMap();
            CreateMap<Position, PositionUpdateDto>().ReverseMap();
        }
    }
}
