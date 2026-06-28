using System;
using System.Threading;
using System.Threading.Tasks;
using EduGrade.Domain.Common;

namespace EduGrade.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<T> Repository<T>() where T : BaseEntity;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}