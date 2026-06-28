using FluentValidation;
using EduGrade.Application.DTOs.Teacher;

namespace EduGrade.Application.Validators.Teacher
{
    public class TeacherCreateValidator : AbstractValidator<TeacherCreateDto>
    {
        public TeacherCreateValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad sahəsi məcburidir.")
                .MaximumLength(20).WithMessage("Ad 20 simvoldan çox olmamalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad sahəsi məcburidir.")
                .MaximumLength(20).WithMessage("Soyad 20 simvoldan çox olmamalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-poçt sahəsi məcburidir.")
                .EmailAddress().WithMessage("Düzgün e-poçt ünvanı daxil edilməlidir.")
                .MaximumLength(100).WithMessage("E-poçt 100 simvoldan çox olmamalıdır.");
        }
    }
}
