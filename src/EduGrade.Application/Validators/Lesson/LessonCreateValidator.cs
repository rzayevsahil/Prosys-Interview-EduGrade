using FluentValidation;
using EduGrade.Application.DTOs.Lesson;

namespace EduGrade.Application.Validators.Lesson
{
    public class LessonCreateValidator : AbstractValidator<LessonCreateDto>
    {
        public LessonCreateValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Dərs kodu məcburidir.")
                .Length(3).WithMessage("Dərs kodu tam olaraq 3 simvoldan ibarət olmalıdır.")
                .Matches("^[A-Za-z0-9]+$").WithMessage("Dərs kodu yalnız hərf və rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Dərs adı məcburidir.")
                .MaximumLength(30).WithMessage("Dərs adı 30 simvoldan çox olmamalıdır.");

            RuleFor(x => x.Grade)
                .InclusiveBetween((short)1, (short)11)
                .WithMessage("Sinif səviyyəsi 1 ilə 11 arasında olmalıdır.");

            RuleFor(x => x.TeacherFirstName)
                .NotEmpty().WithMessage("Müəllimin adı məcburidir.")
                .MaximumLength(20).WithMessage("Müəllimin adı 20 simvoldan çox olmamalıdır.");

            RuleFor(x => x.TeacherLastName)
                .NotEmpty().WithMessage("Müəllimin soyadı məcburidir.")
                .MaximumLength(20).WithMessage("Müəllimin soyadı 20 simvoldan çox olmamalıdır.");
        }
    }
}