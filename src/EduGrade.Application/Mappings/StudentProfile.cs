using AutoMapper;
using EduGrade.Domain.Entities;
using EduGrade.Application.DTOs.Student;

namespace EduGrade.Application.Mappings
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.ApplicationUser != null ? s.ApplicationUser.FirstName : string.Empty))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.ApplicationUser != null ? s.ApplicationUser.LastName : string.Empty));

            CreateMap<StudentCreateDto, Student>();
        }
    }
}