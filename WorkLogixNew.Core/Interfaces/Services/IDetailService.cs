using WorkLogixNew.Core.Entities;

namespace WorkLogixNew.Core.Interfaces.Services
{
    public interface IDetailService
    {
        Task<List<Detail>> GetAllAsync();
        Task<Detail?> GetByIdAsync(int id);
        Task<int> CreateAsync(Detail detail);
        Task<bool> UpdateAsync(Detail detail);
        Task<bool> DeleteAsync(int id);
    }
}
