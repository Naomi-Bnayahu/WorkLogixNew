using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.Entities;
using WorkLogixNew.Core.Interfaces.Repositories;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.Service.Services
{
    public class LeadService : ILeadService
    {
        private readonly ILeadRepository _repo;
        public LeadService(ILeadRepository repo)
        {
            _repo = repo;
        }

        public async Task<Lead> CreateLeadAsync(CreateLeadDto dto)
        {
            var lead = new Lead
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Company = dto.Company,
                Message = dto.Message,
                Plan = dto.Plan,
                Source = "website"
            };

            return await _repo.AddAsync(lead);
        }
    }
}
