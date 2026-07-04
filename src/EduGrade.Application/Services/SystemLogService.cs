using EduGrade.Application.Common.Results;
using System.Threading.Tasks;
using AutoMapper;
using EduGrade.Application.DTOs.Common;
using EduGrade.Application.Extensions;
using EduGrade.Application.Interfaces;
using EduGrade.Domain.Entities;

namespace EduGrade.Application.Services
{
    public class SystemLogService : ISystemLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SystemLogService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task LogActivityAsync(int? userId, string? username, string action, string message, string? ipAddress = null)
        {
            var log = new SystemLog
            {
                UserId = userId,
                Username = username,
                Action = action,
                Message = message,
                IpAddress = ipAddress
            };

            await _unitOfWork.Repository<SystemLog>().AddAsync(log);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IDataResult<PagedResponse<SystemLogDto>>> GetLogsAsync(QueryParameters query)
        {
            var logsQuery = _unitOfWork.Repository<SystemLog>().Query();
            return new SuccessDataResult<PagedResponse<SystemLogDto>>(await logsQuery.ToPagedResponseAsync<SystemLog, SystemLogDto>(query, _mapper));
        }
    }
}
