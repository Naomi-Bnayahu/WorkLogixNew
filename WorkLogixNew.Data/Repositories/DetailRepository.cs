using Microsoft.EntityFrameworkCore;
using WorkLogixNew.Core.Entities;
using WorkLogixNew.Core.Interfaces.Repositories;
using WorkLogixNew.Data;

namespace WorkLogixNew.Data.Repositories
{
    public class DetailRepository : IDetailRepository
    {
        private readonly AppDbContext _context;
        public DetailRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Detail>> GetAllAsync() => await _context.Details.ToListAsync();

        public async Task<Detail?> GetByIdAsync(int id) => await _context.Details.FindAsync(id);

        public async Task AddAsync(Detail detail)
        {
            _context.Details.Add(detail);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Detail detail)
        {
            _context.Details.Update(detail);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Detail detail)
        {
            _context.Details.Remove(detail);
            await _context.SaveChangesAsync();
        }
    }
}
