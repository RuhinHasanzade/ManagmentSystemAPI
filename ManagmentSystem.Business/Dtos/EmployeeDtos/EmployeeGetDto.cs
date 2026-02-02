using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Dtos.EmployeeDtos
{
    public class EmployeeGetDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public string PositionName { get; set; } = string.Empty;
    }
}
