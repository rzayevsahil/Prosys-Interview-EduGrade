using AutoMapper;
using EduGrade.Domain.Entities;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Mappings
{
    public class ExamProfile : Profile
    {
        public ExamProfile()
        {
            CreateMap<Exam, ExamDto>()
                .ForMember(dest => dest.LessonCode, opt => opt.MapFrom(src => src.Lesson.Code))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.Lesson.Name))
                .ForMember(dest => dest.StudentNumber, opt => opt.MapFrom(src => src.Student.Number))
                .ForMember(dest => dest.StudentFirstName, opt => opt.MapFrom(src => src.Student.ApplicationUser != null ? src.Student.ApplicationUser.FirstName : string.Empty))
                .ForMember(dest => dest.StudentLastName, opt => opt.MapFrom(src => src.Student.ApplicationUser != null ? src.Student.ApplicationUser.LastName : string.Empty));

            CreateMap<ExamCreateDto, Exam>();
            CreateMap<ExamUpdateDto, Exam>();
        }
    }
}