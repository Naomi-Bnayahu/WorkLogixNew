using WorkLogixNew.Core.Entities;
using WorkLogixNew.Core.Interfaces.Repositories;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.Service.Services
{
    public class DetailService : IDetailService
    {
        private readonly IDetailRepository _repository;
        public DetailService(IDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Detail>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<Detail?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<int> CreateAsync(Detail detail)
        {
            await _repository.AddAsync(detail);
            return detail.Id;
        }

        public async Task<bool> UpdateAsync(Detail detail)
        {
            var existing = await _repository.GetByIdAsync(detail.Id);
            if (existing == null) return false;

            existing.Name = detail.Name;
            existing.Description = detail.Description;
            existing.Price = detail.Price;

            await _repository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteAsync(existing);
            return true;
        }
    }
}
