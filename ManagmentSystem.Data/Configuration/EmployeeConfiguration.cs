using ManagmentSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Data.Configuration
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {

            builder.Property(e=>e.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(e=>e.LastName).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Salary).IsRequired().HasPrecision(7,2);
            builder.ToTable(opt =>
            {
                opt.HasCheckConstraint("CK_Employee_Age", "[Age] >=18");
                opt.HasCheckConstraint("CK_Employee_Salary", "[Salary] >=420");
            });
            builder.Property(e => e.ImagePath).IsRequired().HasMaxLength(2048);
            builder.HasOne(p=>p.Position).WithMany(p => p.Employees).HasForeignKey(e=>e.PositionId).HasPrincipalKey(p=>p.Id).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
