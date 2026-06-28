using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EduGrade.Domain.Common;

namespace EduGrade.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        IQueryable<T> Query();
    }
}