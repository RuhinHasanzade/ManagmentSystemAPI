using ManagmentSystem.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Core.Entities
{
    public class Employee : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }   
        public decimal Salary { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public int PositionId { get; set; }

        public Position Position { get; set; } = null!;

    }
}
