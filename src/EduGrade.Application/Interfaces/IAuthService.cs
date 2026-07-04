using EduGrade.Application.Common.Results;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Auth;

namespace EduGrade.Application.Interfaces
{
    public interface IAuthService
    {
        Task<IDataResult<LoginResponseDto>> LoginAsync(LoginRequestDto request);
        Task<IDataResult<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<IResult> RegisterAsync(RegisterRequestDto request);
        Task SeedDefaultDataAsync();
        Task<IDataResult<UserProfileDto>> GetProfileAsync(int userId);
        Task<IResult> UpdateProfileAsync(int userId, UpdateProfileDto request);
    }
}
