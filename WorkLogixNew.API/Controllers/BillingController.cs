using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.API.Controllers
{
    [ApiController]
    public class BillingController : Controller
    {
        private readonly IBillingService _billingService;
        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }
        [HttpPost("finalize-paid")]
        public async Task<IActionResult> FinalizePaidCompany(FinalizePaidRequestDTO finalizePaidRequest)
        {
            return Ok(await _billingService.CreateCompanyFromPaidRequestAsync(finalizePaidRequest));
        }
    }
}
