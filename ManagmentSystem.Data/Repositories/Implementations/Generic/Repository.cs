using ManagmentSystem.Core.Entities.Common;
using ManagmentSystem.Data.Context;
using ManagmentSystem.Data.Repositories.Abstractions.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Data.Repositories.Implementations.Generic
{
    internal class Repository<T>(AppDbContext _context) : IRepositry<T> where T : BaseEntity
    {
        public async Task AddAsync(T entity)
        {
           await _context.Set<T>().AddAsync(entity);
            
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public IQueryable<T> GetAll()
        {
           return _context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity;
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public async Task<T?> GetEntityAsync(Expression<Func<T,bool>> expression )
        {
            var entity = await _context.Set<T>().FirstOrDefaultAsync(expression);
            return entity;
        }


        public async Task<bool> AnyEntityAsync(Expression<Func<T, bool>> expression)
        {
            var entity = await _context.Set<T>().AnyAsync(expression);
            return entity;
        }

    }
}
