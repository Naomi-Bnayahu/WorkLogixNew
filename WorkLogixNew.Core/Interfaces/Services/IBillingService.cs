using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.DTOs.Company;

namespace WorkLogixNew.Core.Interfaces.Services
{
    public interface IBillingService
    {
        Task<CompanyDTO> CreateCompanyFromPaidRequestAsync(FinalizePaidRequestDTO finalizePaidRequest);
    }
}
