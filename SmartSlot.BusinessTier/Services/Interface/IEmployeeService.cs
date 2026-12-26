using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Employees;
using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IEmployeeService
    {
        Task<PagedResponse<EmployeeResponse>> GetListAsync(
            RecordStatus? status,
            string? department,
            int page,
            int size,
            CancellationToken cancellationToken = default);

        Task<EmployeeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);

        Task<EmployeeResponse> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<EmployeeWorkloadResponse> GetWorkloadAsync(
            int id,
            DateOnly? fromDate,
            DateOnly? toDate,
            CancellationToken cancellationToken = default);

        Task<IList<EmployeeAvailabilityResponse>> GetAvailabilityAsync(
            int id,
            DateOnly? fromDate,
            DateOnly? toDate,
            CancellationToken cancellationToken = default);

        Task<EmployeeAvailabilityResponse> CreateAvailabilityAsync(
            int employeeId,
            SaveAvailabilityRequest request,
            CancellationToken cancellationToken = default);

        Task<EmployeeAvailabilityResponse> UpdateAvailabilityAsync(
            int availabilityId,
            SaveAvailabilityRequest request,
            CancellationToken cancellationToken = default);

        Task DeleteAvailabilityAsync(int availabilityId, CancellationToken cancellationToken = default);
    }
}
