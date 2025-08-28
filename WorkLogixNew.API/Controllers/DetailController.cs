using Microsoft.AspNetCore.Mvc;
using WorkLogixNew.Core.Entities;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailController : ControllerBase
    {
        private readonly IDetailService _service;

        public DetailController(IDetailService service)
        {
            _service = service;
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<Detail>>> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Detail>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Detail detail)
        {
            var id = await _service.CreateAsync(detail);
            return CreatedAtAction(nameof(GetById), new { id }, detail);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Detail detail)
        {
            if (id != detail.Id) return BadRequest("ID mismatch");
            var success = await _service.UpdateAsync(detail);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}

