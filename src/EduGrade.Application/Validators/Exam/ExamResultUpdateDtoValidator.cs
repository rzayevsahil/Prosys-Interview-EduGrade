using FluentValidation;
using EduGrade.Application.DTOs.Exam;

namespace EduGrade.Application.Validators.Exam
{
    public class ExamResultUpdateDtoValidator : AbstractValidator<ExamResultUpdateDto>
    {
        public ExamResultUpdateDtoValidator()
        {
            RuleFor(x => x.Score)
                .InclusiveBetween((byte)1, (byte)5).When(x => x.Score.HasValue)
                .WithMessage("Qiymət 1 və 5 arasında olmalıdır.");
        }
    }
}
