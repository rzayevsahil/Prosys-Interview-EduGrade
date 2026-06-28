using FluentValidation;
using EduGrade.Application.DTOs.Auth;

namespace EduGrade.Application.Validators.Auth
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
    {
        private static readonly string[] AllowedRoles = ["Admin", "Teacher", "Student"];

        public RegisterRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("İstifadəçi adı məcburidir.")
                .MaximumLength(50).WithMessage("İstifadəçi adı 50 simvoldan çox olmamalıdır.");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Düzgün e-poçt ünvanı daxil edilməlidir.")
                .When(x => !string.IsNullOrEmpty(x.Email));

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrə məcburidir.")
                .MinimumLength(6).WithMessage("Şifrə ən azı 6 simvol olmalıdır.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad sahəsi məcburidir.")
                .MaximumLength(30).WithMessage("Ad 30 simvoldan çox olmamalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad sahəsi məcburidir.")
                .MaximumLength(30).WithMessage("Soyad 30 simvoldan çox olmamalıdır.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Rol məcburidir.")
                .Must(role => role == "Admin" || role == "Teacher" || role == "Student")
                .WithMessage("Rol bunlardan biri olmalıdır: Admin, Teacher, Student.");

            RuleFor(x => x.StudentNumber)
                .NotNull().WithMessage("Student rolu üçün tələbə nömrəsi məcburidir.")
                .InclusiveBetween(10000, 99999).WithMessage("Tələbə nömrəsi 5 rəqəmdən ibarət olmalıdır (10000–99999).")
                .When(x => x.Role == "Student");
        }
    }
}