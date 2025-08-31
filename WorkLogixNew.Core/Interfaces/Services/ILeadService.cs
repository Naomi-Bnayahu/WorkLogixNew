using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.Entities;

namespace WorkLogixNew.Core.Interfaces.Services
{
    public interface ILeadService
    {
        Task<Lead> CreateLeadAsync(CreateLeadDto dto);
    }
}
