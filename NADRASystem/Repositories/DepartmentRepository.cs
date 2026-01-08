using Microsoft.EntityFrameworkCore;
using NADRASystem.Data;
using NADRASystem.Models;
//using NADRASystem.MODELS;

namespace NADRASystem.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<DepartmentModel>> GetAllAsync();
        Task<DepartmentModel?> GetByIdAsync(int id);
        Task<DepartmentModel> CreateAsync(DepartmentModel department);
        Task<DepartmentModel> UpdateAsync(DepartmentModel department);
    }

    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentModel>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<DepartmentModel?> GetByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public async Task<DepartmentModel> CreateAsync(DepartmentModel department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<DepartmentModel> UpdateAsync(DepartmentModel department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
            return department;
        }
    }
}