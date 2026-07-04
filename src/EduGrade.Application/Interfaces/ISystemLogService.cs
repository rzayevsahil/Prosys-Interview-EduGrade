using EduGrade.Application.Common.Results;
using System.Threading.Tasks;
using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.Interfaces
{
    public interface ISystemLogService
    {
        Task LogActivityAsync(int? userId, string? username, string action, string message, string? ipAddress = null);
        Task<IDataResult<PagedResponse<SystemLogDto>>> GetLogsAsync(QueryParameters query);
    }
}
