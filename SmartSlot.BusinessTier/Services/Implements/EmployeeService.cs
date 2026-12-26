using Microsoft.EntityFrameworkCore;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Employees;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;

        public EmployeeService(IUnitOfWork unitOfWork, IClock clock)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
        }

        public async Task<PagedResponse<EmployeeResponse>> GetListAsync(
            RecordStatus? status,
            string? department,
            int page,
            int size,
            CancellationToken cancellationToken = default)
        {
            (page, size) = PagingHelper.Normalize(page, size);
            var normalizedDepartment = string.IsNullOrWhiteSpace(department) ? null : department.Trim();

            var query = _unitOfWork.GetRepository<Employee>()
                .GetQueryable()
                .AsNoTracking()
                .Include(e => e.EmployeeSkills)
                .ThenInclude(es => es.Skill)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(e => e.Status == status.Value);
            }

            if (normalizedDepartment != null)
            {
                query = query.Where(e => e.Department == normalizedDepartment);
            }

            query = query.OrderBy(e => e.FullName);

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResponse<EmployeeResponse>
            {
                Page = page,
                Size = size,
                Total = total,
                TotalPages = (int)Math.Ceiling(total / (double)size),
                Items = items.Select(Map).ToList()
            };
        }

        public async Task<EmployeeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await GetEmployeeAsync(id, asNoTracking: true, includeSkills: true, cancellationToken);
            return Map(employee);
        }

        public async Task<EmployeeResponse> CreateAsync(
            CreateEmployeeRequest request,
            CancellationToken cancellationToken = default)
        {
            var email = NormalizeEmail(request.Email);
            await EnsureEmailUniqueAsync(email, excludeId: null, cancellationToken);
            await EnsureSkillsExistAsync(request.Skills, cancellationToken);

            var employee = new Employee
            {
                FullName = NormalizeRequired(request.FullName, "Full name"),
                Email = email,
                Department = NormalizeRequired(request.Department, "Department"),
                JobTitle = NormalizeRequired(request.JobTitle, "Job title"),
                WeeklyCapacityHours = request.WeeklyCapacityHours,
                Status = request.Status
            };

            foreach (var skill in DistinctSkills(request.Skills))
            {
                employee.EmployeeSkills.Add(new EmployeeSkill
                {
                    SkillId = skill.SkillId,
                    ProficiencyLevel = skill.ProficiencyLevel,
                    YearsOfExperience = skill.YearsOfExperience
                });
            }

            await _unitOfWork.GetRepository<Employee>().InsertAsync(employee, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return await GetByIdAsync(employee.Id, cancellationToken);
        }

        public async Task<EmployeeResponse> UpdateAsync(
            int id,
            UpdateEmployeeRequest request,
            CancellationToken cancellationToken = default)
        {
            var employee = await GetEmployeeAsync(id, asNoTracking: false, includeSkills: true, cancellationToken);
            var email = NormalizeEmail(request.Email);
            await EnsureEmailUniqueAsync(email, excludeId: id, cancellationToken);

            employee.FullName = NormalizeRequired(request.FullName, "Full name");
            employee.Email = email;
            employee.Department = NormalizeRequired(request.Department, "Department");
            employee.JobTitle = NormalizeRequired(request.JobTitle, "Job title");
            employee.WeeklyCapacityHours = request.WeeklyCapacityHours;
            employee.Status = request.Status;

            if (request.Skills != null)
            {
                await EnsureSkillsExistAsync(request.Skills, cancellationToken);
                _unitOfWork.GetRepository<EmployeeSkill>().DeleteRange(employee.EmployeeSkills);
                employee.EmployeeSkills.Clear();

                foreach (var skill in DistinctSkills(request.Skills))
                {
                    employee.EmployeeSkills.Add(new EmployeeSkill
                    {
                        EmployeeId = employee.Id,
                        SkillId = skill.SkillId,
                        ProficiencyLevel = skill.ProficiencyLevel,
                        YearsOfExperience = skill.YearsOfExperience
                    });
                }
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return await GetByIdAsync(employee.Id, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await GetEmployeeAsync(id, asNoTracking: false, includeSkills: false, cancellationToken);

            var hasAssignment = await _unitOfWork
                .GetRepository<ProjectAssignment>()
                .AnyAsync(a => a.EmployeeId == id, cancellationToken);
            var hasRecommendation = await _unitOfWork
                .GetRepository<RecommendationMember>()
                .AnyAsync(m => m.EmployeeId == id, cancellationToken);

            if (hasAssignment || hasRecommendation)
            {
                employee.Status = RecordStatus.Inactive;
            }
            else
            {
                _unitOfWork.GetRepository<Employee>().Delete(employee);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
        }

        public async Task<EmployeeWorkloadResponse> GetWorkloadAsync(
            int id,
            DateOnly? fromDate,
            DateOnly? toDate,
            CancellationToken cancellationToken = default)
        {
            var employee = await GetEmployeeAsync(id, asNoTracking: true, includeSkills: false, cancellationToken);
            var today = DateOnly.FromDateTime(_clock.Now);
            var rangeStart = fromDate ?? today;
            var rangeEnd = toDate ?? today.AddDays(27);

            if (rangeEnd < rangeStart)
            {
                throw new AppException("toDate must be greater than or equal to fromDate.");
            }

            if (rangeEnd.DayNumber - rangeStart.DayNumber > 366)
            {
                throw new AppException("Workload range cannot exceed 366 days.");
            }

            var availabilities = await _unitOfWork.GetRepository<EmployeeAvailability>().GetListAsync(
                predicate: a => a.EmployeeId == id && a.StartDate <= rangeEnd && a.EndDate >= rangeStart,
                cancellationToken: cancellationToken);

            var assignments = await _unitOfWork.GetRepository<ProjectAssignment>().GetListAsync(
                predicate: a => a.EmployeeId == id && a.StartDate <= rangeEnd && a.EndDate >= rangeStart,
                cancellationToken: cancellationToken);

            return new EmployeeWorkloadResponse
            {
                EmployeeId = employee.Id,
                FullName = employee.FullName,
                FromDate = rangeStart,
                ToDate = rangeEnd,
                Weeks = WorkloadCalculator.CalculateWeeks(
                    employee,
                    availabilities,
                    assignments,
                    rangeStart,
                    rangeEnd)
            };
        }

        public async Task<IList<EmployeeAvailabilityResponse>> GetAvailabilityAsync(
            int id,
            DateOnly? fromDate,
            DateOnly? toDate,
            CancellationToken cancellationToken = default)
        {
            await GetEmployeeAsync(id, asNoTracking: true, includeSkills: false, cancellationToken);

            var items = await _unitOfWork.GetRepository<EmployeeAvailability>().GetListAsync(
                predicate: a =>
                    a.EmployeeId == id &&
                    (!fromDate.HasValue || a.EndDate >= fromDate.Value) &&
                    (!toDate.HasValue || a.StartDate <= toDate.Value),
                orderBy: q => q.OrderBy(a => a.StartDate).ThenBy(a => a.EndDate),
                cancellationToken: cancellationToken);

            return items.Select(MapAvailability).ToList();
        }

        public async Task<EmployeeAvailabilityResponse> CreateAvailabilityAsync(
            int employeeId,
            SaveAvailabilityRequest request,
            CancellationToken cancellationToken = default)
        {
            var employee = await GetEmployeeAsync(employeeId, asNoTracking: true, includeSkills: false, cancellationToken);
            ValidateAvailability(employee, request);

            var entity = new EmployeeAvailability
            {
                EmployeeId = employeeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                UnavailableHoursPerWeek = request.UnavailableHoursPerWeek,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim()
            };

            await _unitOfWork.GetRepository<EmployeeAvailability>().InsertAsync(entity, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapAvailability(entity);
        }

        public async Task<EmployeeAvailabilityResponse> UpdateAvailabilityAsync(
            int availabilityId,
            SaveAvailabilityRequest request,
            CancellationToken cancellationToken = default)
        {
            var entity = await _unitOfWork.GetRepository<EmployeeAvailability>().FirstOrDefaultAsync(
                predicate: a => a.Id == availabilityId,
                asNoTracking: false,
                cancellationToken: cancellationToken)
                ?? throw new NotFoundAppException("Availability period not found.");

            var employee = await GetEmployeeAsync(entity.EmployeeId, asNoTracking: true, includeSkills: false, cancellationToken);
            ValidateAvailability(employee, request);

            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.UnavailableHoursPerWeek = request.UnavailableHoursPerWeek;
            entity.Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();

            await _unitOfWork.CommitAsync(cancellationToken);
            return MapAvailability(entity);
        }

        public async Task DeleteAvailabilityAsync(int availabilityId, CancellationToken cancellationToken = default)
        {
            var entity = await _unitOfWork.GetRepository<EmployeeAvailability>().FirstOrDefaultAsync(
                predicate: a => a.Id == availabilityId,
                asNoTracking: false,
                cancellationToken: cancellationToken)
                ?? throw new NotFoundAppException("Availability period not found.");

            _unitOfWork.GetRepository<EmployeeAvailability>().Delete(entity);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private static void ValidateAvailability(Employee employee, SaveAvailabilityRequest request)
        {
            if (request.StartDate > request.EndDate)
            {
                throw new AppException("Start date must be on or before end date.");
            }

            if (request.UnavailableHoursPerWeek > employee.WeeklyCapacityHours)
            {
                throw new AppException("Unavailable hours cannot exceed the employee weekly capacity.");
            }
        }

        private static EmployeeAvailabilityResponse MapAvailability(EmployeeAvailability availability)
        {
            return new EmployeeAvailabilityResponse
            {
                Id = availability.Id,
                EmployeeId = availability.EmployeeId,
                StartDate = availability.StartDate,
                EndDate = availability.EndDate,
                UnavailableHoursPerWeek = availability.UnavailableHoursPerWeek,
                Reason = availability.Reason
            };
        }

        private async Task<Employee> GetEmployeeAsync(
            int id,
            bool asNoTracking,
            bool includeSkills,
            CancellationToken cancellationToken)
        {
            var query = _unitOfWork.GetRepository<Employee>().GetQueryable();
            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            if (includeSkills)
            {
                query = query.Include(e => e.EmployeeSkills).ThenInclude(es => es.Skill);
            }

            var employee = await query.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
            if (employee == null)
            {
                throw new NotFoundAppException("Employee not found.");
            }

            return employee;
        }

        private async Task EnsureEmailUniqueAsync(string email, int? excludeId, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.GetRepository<Employee>().AnyAsync(
                e => e.Email == email && (!excludeId.HasValue || e.Id != excludeId.Value),
                cancellationToken);

            if (exists)
            {
                throw new ConflictAppException("Employee email already exists.");
            }
        }

        private async Task EnsureSkillsExistAsync(
            IEnumerable<EmployeeSkillRequest> skills,
            CancellationToken cancellationToken)
        {
            var skillIds = skills.Select(s => s.SkillId).Distinct().ToList();
            if (skillIds.Count == 0)
            {
                return;
            }

            var existingCount = await _unitOfWork.GetRepository<Skill>()
                .GetQueryable()
                .CountAsync(s => skillIds.Contains(s.Id), cancellationToken);

            if (existingCount != skillIds.Count)
            {
                throw new AppException("One or more skills do not exist.");
            }
        }

        private static IEnumerable<EmployeeSkillRequest> DistinctSkills(IEnumerable<EmployeeSkillRequest> skills)
        {
            return skills
                .GroupBy(s => s.SkillId)
                .Select(g => g.Last());
        }

        private static EmployeeResponse Map(Employee employee)
        {
            return new EmployeeResponse
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                Department = employee.Department,
                JobTitle = employee.JobTitle,
                WeeklyCapacityHours = employee.WeeklyCapacityHours,
                Status = employee.Status,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt,
                Skills = employee.EmployeeSkills
                    .OrderBy(es => es.Skill.Name)
                    .Select(es => new EmployeeSkillResponse
                    {
                        SkillId = es.SkillId,
                        SkillName = es.Skill?.Name ?? string.Empty,
                        Category = es.Skill?.Category ?? string.Empty,
                        ProficiencyLevel = es.ProficiencyLevel,
                        YearsOfExperience = es.YearsOfExperience
                    })
                    .ToList()
            };
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static string NormalizeRequired(string value, string fieldName)
        {
            var normalized = value.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                throw new AppException($"{fieldName} is required.");
            }

            return normalized;
        }
    }
}
