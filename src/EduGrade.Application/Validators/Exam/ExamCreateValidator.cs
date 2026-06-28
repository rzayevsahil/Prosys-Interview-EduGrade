using FluentValidation;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Validators.Exam
{
    public class ExamCreateValidator : AbstractValidator<ExamCreateDto>
    {
        public ExamCreateValidator()
        {
            RuleFor(x => x.LessonId)
                .GreaterThan(0).WithMessage("Düzgün dərs seçilməlidir.");

            RuleFor(x => x.StudentId)
                .GreaterThan(0).WithMessage("Düzgün tələbə seçilməlidir.");

            RuleFor(x => x.ExamDate)
                .NotEmpty().WithMessage("İmtahan tarixi məcburidir.")
                .LessThanOrEqualTo(DateTime.UtcNow.Date.AddDays(1))
                .WithMessage("İmtahan tarixi gələcəkdə ola bilməz.");

            RuleFor(x => x.Score)
                .InclusiveBetween((byte)0, (byte)5)
                .WithMessage("Qiymət 0 ilə 5 arasında olmalıdır.");
        }
    }
}