using AutoMapper;
using EduGrade.Domain.Entities;
using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.Mappings
{
    public class SystemLogProfile : Profile
    {
        public SystemLogProfile()
        {
            CreateMap<SystemLog, SystemLogDto>();
        }
    }
}