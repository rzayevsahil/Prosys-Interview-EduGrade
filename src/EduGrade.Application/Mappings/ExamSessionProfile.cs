using System.Linq;
using AutoMapper;
using EduGrade.Domain.Entities;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Mappings
{
    public class ExamSessionProfile : Profile
    {
        public ExamSessionProfile()
        {
            CreateMap<ExamSession, ExamSessionDto>()
                .ForMember(dest => dest.LessonCode, opt => opt.MapFrom(src => src.Lesson.Code))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.Lesson.Name))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => 
                    src.Lesson != null && src.Lesson.Teacher != null && src.Lesson.Teacher.ApplicationUser != null 
                    ? src.Lesson.Teacher.ApplicationUser.FirstName + " " + src.Lesson.Teacher.ApplicationUser.LastName 
                    : null))
                .ForMember(dest => dest.TotalStudents, opt => opt.MapFrom(src => src.Results.Count(r => !r.IsDeleted)))
                .ForMember(dest => dest.GradedStudents, opt => opt.MapFrom(src => src.Results.Count(r => !r.IsDeleted && r.Score.HasValue)))
                .ForMember(dest => dest.AverageScore, opt => opt.MapFrom(src =>
                    src.Results.Any(r => !r.IsDeleted && r.Score.HasValue)
                        ? (double?)src.Results.Where(r => !r.IsDeleted && r.Score.HasValue).Average(r => (double)r.Score!.Value)
                        : null));

            CreateMap<ExamSessionCreateDto, ExamSession>();
            CreateMap<ExamSessionUpdateDto, ExamSession>();

            CreateMap<ExamResult, ExamResultDto>()
                .ForMember(dest => dest.StudentNumber, opt => opt.MapFrom(src => src.Student.Number))
                .ForMember(dest => dest.StudentFirstName, opt => opt.MapFrom(src =>
                    src.Student.ApplicationUser != null ? src.Student.ApplicationUser.FirstName : string.Empty))
                .ForMember(dest => dest.StudentLastName, opt => opt.MapFrom(src =>
                    src.Student.ApplicationUser != null ? src.Student.ApplicationUser.LastName : string.Empty))
                .ForMember(dest => dest.LessonCode, opt => opt.MapFrom(src => src.ExamSession != null ? src.ExamSession.Lesson.Code : string.Empty))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.ExamSession != null ? src.ExamSession.Lesson.Name : string.Empty))
                .ForMember(dest => dest.ExamDate, opt => opt.MapFrom(src => src.ExamSession != null ? src.ExamSession.ExamDate : default))
                .ForMember(dest => dest.SessionTitle, opt => opt.MapFrom(src => src.ExamSession != null ? src.ExamSession.Title : null));
        }
    }
}
