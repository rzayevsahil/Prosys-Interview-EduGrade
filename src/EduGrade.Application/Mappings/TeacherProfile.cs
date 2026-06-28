using AutoMapper;
using EduGrade.Application.DTOs.Teacher;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Mappings
{
    public class TeacherProfile : Profile
    {
        public TeacherProfile()
        {
            CreateMap<Teacher, TeacherDto>()
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.ApplicationUser != null ? s.ApplicationUser.FirstName : string.Empty))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.ApplicationUser != null ? s.ApplicationUser.LastName : string.Empty))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.CreatedAt.ToString("yyyy-MM-dd HH:mm")));

            CreateMap<TeacherCreateDto, Teacher>();
        }
    }
}
