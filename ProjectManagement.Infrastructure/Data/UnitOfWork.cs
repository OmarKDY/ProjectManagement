using ProjectManagement.Core.Entities;
using ProjectManagement.Core.Interfaces;
using ProjectManagement.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IRepository<Project> _projectRepository;
        private IRepository<ProjectTask> _taskRepository;
        private IRepository<User> _userRepository;
        private IRepository<ProjectUser> _projectUserRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<Project> ProjectRepository =>
            _projectRepository ??= new Repository<Project>(_context);

        public IRepository<ProjectTask> TaskRepository =>
            _taskRepository ??= new Repository<ProjectTask>(_context);

        public IRepository<User> UserRepository =>
            _userRepository ??= new Repository<User>(_context);

        public IRepository<ProjectUser> ProjectUserRepository =>
            _projectUserRepository ??= new Repository<ProjectUser>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _context.Database.CommitTransactionAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            await _context.Database.RollbackTransactionAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
