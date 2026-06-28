using FluentValidation;
using EduGrade.Application.DTOs.Student;

namespace EduGrade.Application.Validators.Student
{
    public class StudentCreateValidator : AbstractValidator<StudentCreateDto>
    {
        public StudentCreateValidator()
        {
            RuleFor(x => x.Number)
                .InclusiveBetween(10000, 99999)
                .WithMessage("Tələbə nömrəsi 5 rəqəmdən ibarət olmalıdır (10000–99999).");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad sahəsi məcburidir.")
                .MaximumLength(30).WithMessage("Ad 30 simvoldan çox olmamalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad sahəsi məcburidir.")
                .MaximumLength(30).WithMessage("Soyad 30 simvoldan çox olmamalıdır.");

            RuleFor(x => x.Grade)
                .InclusiveBetween((short)1, (short)11)
                .WithMessage("Sinif səviyyəsi 1 ilə 11 arasında olmalıdır.");
        }
    }
}