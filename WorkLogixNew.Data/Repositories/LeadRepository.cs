using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkLogixNew.Core.Entities;
using WorkLogixNew.Core.Interfaces.Repositories;

namespace WorkLogixNew.Data.Repositories
{
    public class LeadRepository : ILeadRepository
    {
        private readonly AppDbContext _context;
        public LeadRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Lead> AddAsync(Lead lead)
        {
            _context.Leads.Add(lead);
            await _context.SaveChangesAsync();
            return lead;
        }
    }
}

