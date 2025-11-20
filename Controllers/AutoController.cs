using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tec_Web_Entidad.Models;
using Tec_Web_Entidad.Models.DTOS;
using Tec_Web_Entidad.Services;

namespace Tec_Web_Entidad.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AutoController : ControllerBase
    {
        private readonly IAutoService _service;
        public AutoController(IAutoService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAllAutos()
        {
            IEnumerable<Auto> items = await _service.GetAll();
            return Ok(items);
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetOne(Guid id)
        {
            var auto = await _service.GetOne(id);
            if (auto == null) return NotFound();
            return Ok(auto);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateAuto([FromBody] CreateAutoDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var auto = await _service.CreateAuto(dto);
            return CreatedAtAction(nameof(GetOne), new { id = auto.Id }, auto);
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> UpdateAuto([FromBody] UpdateAutoDto dto, Guid id)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            try
            {
                var auto = await _service.UpdateAuto(dto, id);
                return CreatedAtAction(nameof(GetOne), new { id = auto.Id }, auto);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteAuto(Guid id)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            await _service.DeleteAuto(id);
            return NoContent();
        }
    }
}