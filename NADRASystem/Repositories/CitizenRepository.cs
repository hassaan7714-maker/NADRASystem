using Microsoft.EntityFrameworkCore;
using NADRASystem.Data;
using NADRASystem.Models;
//using NADRASystem.MODELS;

namespace NADRASystem.Repositories
{
    public interface ICitizenRepository
    {
        Task<IEnumerable<CitizenModel>> GetAllAsync();
        Task<CitizenModel?> GetByIdAsync(int id);
        Task<CitizenModel?> GetByCNICAsync(string cnic);
        Task<CitizenModel> CreateAsync(CitizenModel citizen);
        Task<CitizenModel> UpdateAsync(CitizenModel citizen);
        Task<bool> DeleteAsync(int id);
        Task<bool> CNICExistsAsync(string cnic);
    }

    public class CitizenRepository : ICitizenRepository
    {
        private readonly ApplicationDbContext _context;

        public CitizenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CitizenModel>> GetAllAsync()
        {
            return await _context.Citizens.ToListAsync();
        }

        public async Task<CitizenModel?> GetByIdAsync(int id)
        {
            return await _context.Citizens.FindAsync(id);
        }

        public async Task<CitizenModel?> GetByCNICAsync(string cnic)
        {
            return await _context.Citizens
                .FirstOrDefaultAsync(c => c.CNIC == cnic);
        }

        public async Task<CitizenModel> CreateAsync(CitizenModel citizen)
        {
            _context.Citizens.Add(citizen);
            await _context.SaveChangesAsync();
            return citizen;
        }

        public async Task<CitizenModel> UpdateAsync(CitizenModel citizen)
        {
            _context.Citizens.Update(citizen);
            await _context.SaveChangesAsync();
            return citizen;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var citizen = await _context.Citizens.FindAsync(id);
            if (citizen == null) return false;

            citizen.IsAlive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CNICExistsAsync(string cnic)
        {
            return await _context.Citizens.AnyAsync(c => c.CNIC == cnic);
        }
    }
}