using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NADRASystem.DTOs;
using NADRASystem.Services;
using System.Security.Claims;

namespace NADRASystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UpdateRequestsController : ControllerBase
    {
        private readonly IUpdateRequestService _service;

        public UpdateRequestsController(IUpdateRequestService service)
        {
            _service = service;
        }

        // GET: api/UpdateRequests
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllRequests()
        {
            try
            {
                var requests = await _service.GetAllRequestsAsync();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/UpdateRequests/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            try
            {
                var request = await _service.GetRequestByIdAsync(id);
                if (request == null)
                    return NotFound(new { message = "Request not found" });

                return Ok(request);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/UpdateRequests/pending
        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            try
            {
                var requests = await _service.GetPendingRequestsAsync();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/UpdateRequests/department/my
        [HttpGet("department/my")]
        [Authorize(Roles = "DepartmentOfficer")]
        public async Task<IActionResult> GetMyDepartmentRequests()
        {
            try
            {
                var deptIdClaim = User.FindFirst("DepartmentId")?.Value;
                if (string.IsNullOrEmpty(deptIdClaim))
                    return BadRequest(new { message = "Department ID not found in token" });

                var departmentId = int.Parse(deptIdClaim);
                var requests = await _service.GetRequestsByDepartmentAsync(departmentId);
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST: api/UpdateRequests
        [HttpPost]
        [Authorize(Roles = "DepartmentOfficer")]
        public async Task<IActionResult> CreateRequest([FromBody] UpdateRequestCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var deptIdClaim = User.FindFirst("DepartmentId")?.Value;
                if (string.IsNullOrEmpty(deptIdClaim))
                    return BadRequest(new { message = "Department ID not found in token" });

                var departmentId = int.Parse(deptIdClaim);
                var request = await _service.CreateRequestAsync(dto, departmentId);
                return CreatedAtAction(nameof(GetRequestById), new { id = request.RequestId }, request);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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

        // PUT: api/UpdateRequests/5/process
        [HttpPut("{id}/process")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessRequest(int id, [FromBody] UpdateRequestProcessDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (dto.Status != "Approved" && dto.Status != "Rejected")
                    return BadRequest(new { message = "Status must be either 'Approved' or 'Rejected'" });

                var request = await _service.ProcessRequestAsync(id, dto);
                return Ok(request);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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
    }
}