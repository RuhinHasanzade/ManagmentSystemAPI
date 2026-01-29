using ManagmentSystem.Core.Entities;
using ManagmentSystem.Data.Context;
using ManagmentSystem.Data.Repositories.Abstractions;
using ManagmentSystem.Data.Repositories.Implementations.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Data.Repositories.Implementations
{
    internal class EmployeeRepository(AppDbContext _context) : Repository<Employee>(_context) , IEmployeeRepository
    {
    }
}
