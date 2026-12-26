using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Employees;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Enums;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] RecordStatus? status,
            [FromQuery] string? department,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _employeeService.GetListAsync(status, department, page, size, cancellationToken);
            return Ok(ApiResponse<PagedResponse<EmployeeResponse>>.Ok(result, "Get employees successfully"));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<EmployeeResponse>.Ok(result, "Get employee successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmployeeRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse<EmployeeResponse>.Ok(result, "Create employee successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateEmployeeRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<EmployeeResponse>.Ok(result, "Update employee successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _employeeService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse.Ok("Delete employee successfully"));
        }

        [HttpGet("{id:int}/workload")]
        public async Task<IActionResult> GetWorkload(
            int id,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetWorkloadAsync(id, fromDate, toDate, cancellationToken);
            return Ok(ApiResponse<EmployeeWorkloadResponse>.Ok(result, "Get employee workload successfully"));
        }

        [HttpGet("{id:int}/availability")]
        public async Task<IActionResult> GetAvailability(
            int id,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetAvailabilityAsync(id, fromDate, toDate, cancellationToken);
            return Ok(ApiResponse<IList<EmployeeAvailabilityResponse>>.Ok(result, "Get employee availability successfully"));
        }

        [HttpPost("{id:int}/availability")]
        public async Task<IActionResult> CreateAvailability(
            int id,
            [FromBody] SaveAvailabilityRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.CreateAvailabilityAsync(id, request, cancellationToken);
            return Ok(ApiResponse<EmployeeAvailabilityResponse>.Ok(result, "Create availability successfully"));
        }

        [HttpPut("~/api/availabilities/{availabilityId:int}")]
        public async Task<IActionResult> UpdateAvailability(
            int availabilityId,
            [FromBody] SaveAvailabilityRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.UpdateAvailabilityAsync(availabilityId, request, cancellationToken);
            return Ok(ApiResponse<EmployeeAvailabilityResponse>.Ok(result, "Update availability successfully"));
        }

        [HttpDelete("~/api/availabilities/{availabilityId:int}")]
        public async Task<IActionResult> DeleteAvailability(
            int availabilityId,
            CancellationToken cancellationToken)
        {
            await _employeeService.DeleteAvailabilityAsync(availabilityId, cancellationToken);
            return Ok(ApiResponse.Ok("Delete availability successfully"));
        }
    }
}
