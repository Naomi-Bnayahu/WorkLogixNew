using WorkLogixNew.Core.Entities;

namespace WorkLogixNew.Core.Interfaces.Repositories
{
    public interface IDetailRepository
    {
        Task<List<Detail>> GetAllAsync();
        Task<Detail?> GetByIdAsync(int id);
        Task AddAsync(Detail detail);
        Task UpdateAsync(Detail detail);
        Task DeleteAsync(Detail detail);
    }
}
