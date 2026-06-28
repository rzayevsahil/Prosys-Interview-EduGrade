using AutoMapper;
using EduGrade.Domain.Entities;
using EduGrade.Application.DTOs.Lesson;

namespace EduGrade.Application.Mappings
{
    public class LessonProfile : Profile
    {
        public LessonProfile()
        {
            CreateMap<Lesson, LessonDto>();
            CreateMap<LessonCreateDto, Lesson>();
        }
    }
}