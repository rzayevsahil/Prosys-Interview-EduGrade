using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using EduGrade.Application.Interfaces;
using EduGrade.Application.Services;

namespace EduGrade.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddMaps(Assembly.GetExecutingAssembly()));

            // FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddScoped<ILessonService, LessonService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<ITeacherService, TeacherService>();
            services.AddScoped<IExamSessionService, ExamSessionService>();
            services.AddScoped<ISystemLogService, SystemLogService>();

            return services;
        }
    }
}