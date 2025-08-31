using WorkLogixNew.Core.Entities;
namespace WorkLogixNew.Core.Interfaces.Repositories
{
    public interface ILeadRepository
    {
        Task<Lead> AddAsync(Lead lead);
    }
}