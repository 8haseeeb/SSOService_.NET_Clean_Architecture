// File: SSOService.API/Controllers/DivisionController.cs
using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.Division;
using SSOService.Application.Services;

namespace SSOService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionController : ControllerBase
    {
        private readonly DivisionService _service;

        public DivisionController(DivisionService service)
        {
            _service = service;
        }

        // CREATE DIVISION
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDivisionDto dto)
        {
            var response = await _service.AddDivisionAsync(dto);
            return Ok(response);
        }

        // GET ALL DIVISIONS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var divisions = await _service.GetAllDivisionsAsync();
            return Ok(divisions);
        }

        // GET DIVISION BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var division = await _service.GetDivisionByIdAsync(id);
            if (division == null) return NotFound();
            return Ok(division);
        }

        // UPDATE DIVISION
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDivisionDto dto)
        {
            var division = await _service.UpdateDivisionAsync(id, dto);
            if (division == null) return NotFound();
            return Ok(division);
        }

        // DELETE DIVISION
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteDivisionAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Division deleted successfully" });
        }
    }
}
