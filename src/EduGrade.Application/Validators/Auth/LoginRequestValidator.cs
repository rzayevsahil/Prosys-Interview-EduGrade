using FluentValidation;
using EduGrade.Application.DTOs.Auth;

namespace EduGrade.Application.Validators.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("İstifadəçi adı məcburidir.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrə məcburidir.");
        }
    }
}