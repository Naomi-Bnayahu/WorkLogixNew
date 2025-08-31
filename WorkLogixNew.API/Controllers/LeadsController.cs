using Microsoft.AspNetCore.Mvc;
using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.API.Controllers
{
 
    [ApiController]
    [Route("api/[controller]")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _service;
        public LeadsController(ILeadService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLead([FromBody] CreateLeadDto dto)
        {
            var lead = await _service.CreateLeadAsync(dto);
            return CreatedAtAction(nameof(CreateLead), new { id = lead.Id }, lead);
        }
    }

}
