using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class EmployeeConfiguration : BaseEntityConfiguration<Employee>
{
    public override void Configure(EntityTypeBuilder<Employee> builder)
    {
        base.Configure(builder);

        builder.ToTable("Employees");

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.RoleId)
            .IsRequired();

        builder.Property(e => e.HiringDate)
            .IsRequired();

        builder.Property(e => e.ResignationDate)
            .IsRequired(false);
        
        builder.Property(e => e.DepartmentId)
            .IsRequired();

        builder.Property(e => e.Salary)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(e => e.ManagerId)
            .IsRequired(false);

        builder.Property(e => e.PIS)
            .HasMaxLength(11)
            .IsUnicode(false);

        builder.HasOne(e => e.User)
            .WithOne(u => u.Employee)
            .HasForeignKey<Employee>(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Role)
            .WithMany(r => r.Employees)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Manager)
            .WithMany(e => e.Employees)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Department)
            .WithMany(dep => dep.Employees)
            .HasForeignKey(dep => dep.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.UserId).IsUnique();
        builder.HasIndex(e => e.RoleId);
        builder.HasIndex(e => e.ManagerId);
        builder.HasIndex(e => e.DepartmentId);
    }
}