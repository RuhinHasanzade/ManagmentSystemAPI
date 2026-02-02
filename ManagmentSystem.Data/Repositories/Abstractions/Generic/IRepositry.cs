using ManagmentSystem.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Data.Repositories.Abstractions.Generic
{
    public interface IRepositry<T> where T : BaseEntity
    {
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(int id);

        Task<int> SaveChangeAsync();
        Task<T?> GetEntityAsync(Expression<Func<T, bool>> expression);
        Task<bool> AnyEntityAsync(Expression<Func<T, bool>> expression);

    }
}
