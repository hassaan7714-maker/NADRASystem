using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NADRASystem.DTOs;
using NADRASystem.Services;

namespace NADRASystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CitizensController : ControllerBase
    {
        private readonly ICitizenService _service;

        public CitizensController(ICitizenService service)
        {
            _service = service;
        }

        // GET: api/Citizens
        [HttpGet]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public async Task<IActionResult> GetAllCitizens()
        {
            try
            {
                var citizens = await _service.GetAllCitizensAsync();
                return Ok(citizens);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/Citizens/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public async Task<IActionResult> GetCitizenById(int id)
        {
            try
            {
                var citizen = await _service.GetCitizenByIdAsync(id);
                if (citizen == null)
                    return NotFound(new { message = "Citizen not found" });

                return Ok(citizen);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/Citizens/verify/12345-1234567-1
        [HttpGet("verify/{cnic}")]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public async Task<IActionResult> VerifyCitizenByCNIC(string cnic)
        {
            try
            {
                var citizen = await _service.GetCitizenByCNICAsync(cnic);
                if (citizen == null)
                    return NotFound(new { message = "Citizen not found" });

                return Ok(citizen);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST: api/Citizens
        [HttpPost]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public async Task<IActionResult> CreateCitizen([FromBody] CitizenCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var citizen = await _service.CreateCitizenAsync(dto);
                return CreatedAtAction(nameof(GetCitizenById), new { id = citizen.CitizenId }, citizen);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // PUT: api/Citizens/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCitizen(int id, [FromBody] CitizenUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var citizen = await _service.UpdateCitizenAsync(id, dto);
                return Ok(citizen);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // DELETE: api/Citizens/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateCitizen(int id)
        {
            try
            {
                var result = await _service.DeactivateCitizenAsync(id);
                if (!result)
                    return NotFound(new { message = "Citizen not found" });

                return Ok(new { message = "Citizen deactivated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}