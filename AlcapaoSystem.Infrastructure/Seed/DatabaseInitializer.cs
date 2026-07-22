using AlcapaoSystem.Application.Interfaces.Services;
using AlcapaoSystem.Domain.Entities;
using AlcapaoSystem.Domain.Enums;
using AlcapaoSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AlcapaoSystem.Infrastructure.Seed
{
    public sealed class DatabaseInitializer
    {
        private readonly AlcapaoSystemDbContext _context;
        private readonly IPasswordService _passwordService;

        private const string AdminName = "Administrador";
        private const string AdminEmail = "admin@alcapao.com";
        private const string AdminPassword = "Admin123";
        private const string AdminDepartmentName = "Administration";
        public DatabaseInitializer(AlcapaoSystemDbContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task InitializeAsync()
        {
            // Cria o banco caso não exista e aplica as migrações pendentes
            await _context.Database.MigrateAsync();

            if (await _context.Users.AnyAsync())
            {
                return;
            }

            await CreateAdminstratorAsync();
        }

        public async Task CreateAdminstratorAsync()
        {

            var administratorRole = new Role
            {
                Name = "Administrator"
            };

            var department = new Department
            {
                Name = AdminDepartmentName,
                Description = "Setor de Administração Geral"
            };

            var administratorUser = new User
            {
                Name = AdminName,
                Email = AdminEmail,
                PasswordHash = _passwordService.HashPassword(null!, AdminPassword),
                CPF = "00000000000",
                BirthDay = DateTime.Now,
                Gender = Gender.Male,
                ExpiredPassword = false,
                IsEmailConfirmed = true
            };

            var employee = new Employee
            {
                User = administratorUser,
                Role = administratorRole,
                Department = department,
                HiringDate = DateTime.Today,
            };

            _context.AddRange(
                administratorRole,
                department,
                administratorUser,
                employee
                );

            await _context.SaveChangesAsync();
        }
    }
}
