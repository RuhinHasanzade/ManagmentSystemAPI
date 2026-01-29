using ManagmentSystem.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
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

    }
}
