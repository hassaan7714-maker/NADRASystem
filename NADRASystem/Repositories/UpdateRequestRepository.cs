using Microsoft.EntityFrameworkCore;
using NADRASystem.Data;
using NADRASystem.Models;
//using NADRASystem.MODELS;

namespace NADRASystem.Repositories
{
    public interface IUpdateRequestRepository
    {
        Task<IEnumerable<CitizenUpdateRequestModel>> GetAllAsync();
        Task<CitizenUpdateRequestModel?> GetByIdAsync(int id);
        Task<IEnumerable<CitizenUpdateRequestModel>> GetByDepartmentAsync(int deptId);
        Task<IEnumerable<CitizenUpdateRequestModel>> GetPendingAsync();
        Task<CitizenUpdateRequestModel> CreateAsync(CitizenUpdateRequestModel request);
        Task<CitizenUpdateRequestModel> UpdateAsync(CitizenUpdateRequestModel request);
    }

    public class UpdateRequestRepository : IUpdateRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public UpdateRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CitizenUpdateRequestModel>> GetAllAsync()
        {
            return await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department)
                .OrderByDescending(r => r.RequestedDate)
                .ToListAsync();
        }

        public async Task<CitizenUpdateRequestModel?> GetByIdAsync(int id)
        {
            return await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department)
                .FirstOrDefaultAsync(r => r.RequestId == id);
        }

        public async Task<IEnumerable<CitizenUpdateRequestModel>> GetByDepartmentAsync(int deptId)
        {
            return await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department)
                .Where(r => r.RequestedByDepartmentId == deptId)
                .OrderByDescending(r => r.RequestedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<CitizenUpdateRequestModel>> GetPendingAsync()
        {
            return await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department)
                .Where(r => r.Status == "Pending")
                .OrderByDescending(r => r.RequestedDate)
                .ToListAsync();
        }

        public async Task<CitizenUpdateRequestModel> CreateAsync(CitizenUpdateRequestModel request)
        {
            _context.CitizenUpdateRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<CitizenUpdateRequestModel> UpdateAsync(CitizenUpdateRequestModel request)
        {
            _context.CitizenUpdateRequests.Update(request);
            await _context.SaveChangesAsync();
            return request;
        }
    }
}