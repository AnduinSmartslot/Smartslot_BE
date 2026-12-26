using Microsoft.EntityFrameworkCore;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Projects;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<ProjectResponse>> GetListAsync(
            ProjectStatus? status,
            ProjectPriority? priority,
            int page,
            int size,
            CancellationToken cancellationToken = default)
        {
            (page, size) = PagingHelper.Normalize(page, size);

            var query = _unitOfWork.GetRepository<Project>()
                .GetQueryable()
                .AsNoTracking()
                .Include(p => p.ProjectRequirements)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(p => p.Priority == priority.Value);
            }

            query = query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Name);

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResponse<ProjectResponse>
            {
                Page = page,
                Size = size,
                Total = total,
                TotalPages = (int)Math.Ceiling(total / (double)size),
                Items = items.Select(Map).ToList()
            };
        }

        public async Task<ProjectResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var project = await GetProjectAsync(id, asNoTracking: true, cancellationToken);
            return Map(project);
        }

        public async Task<ProjectResponse> CreateAsync(
            CreateProjectRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidateProject(request.Name, request.StartDate, request.EndDate, request.Priority, request.Status, request.EstimatedEffort);

            var project = new Project
            {
                Name = request.Name.Trim(),
                Description = NormalizeOptional(request.Description),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Priority = request.Priority,
                Status = request.Status,
                EstimatedEffort = request.EstimatedEffort
            };

            await _unitOfWork.GetRepository<Project>().InsertAsync(project, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(project);
        }

        public async Task<ProjectResponse> UpdateAsync(
            int id,
            UpdateProjectRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidateProject(request.Name, request.StartDate, request.EndDate, request.Priority, request.Status, request.EstimatedEffort);

            var project = await GetProjectAsync(id, asNoTracking: false, cancellationToken);
            project.Name = request.Name.Trim();
            project.Description = NormalizeOptional(request.Description);
            project.StartDate = request.StartDate;
            project.EndDate = request.EndDate;
            project.Priority = request.Priority;
            project.Status = request.Status;
            project.EstimatedEffort = request.EstimatedEffort;

            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(project);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var project = await GetProjectAsync(id, asNoTracking: false, cancellationToken);

            var hasRecommendation = await _unitOfWork
                .GetRepository<RecommendationRun>()
                .AnyAsync(r => r.ProjectId == id, cancellationToken);
            var hasAssignment = await _unitOfWork
                .GetRepository<ProjectAssignment>()
                .AnyAsync(a => a.ProjectId == id, cancellationToken);

            if (hasRecommendation || hasAssignment)
            {
                project.Status = ProjectStatus.Cancelled;
            }
            else
            {
                var requirements = await _unitOfWork.GetRepository<ProjectRequirement>().GetListAsync(
                    predicate: r => r.ProjectId == id,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);

                _unitOfWork.GetRepository<ProjectRequirement>().DeleteRange(requirements);
                _unitOfWork.GetRepository<Project>().Delete(project);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task<Project> GetProjectAsync(int id, bool asNoTracking, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.GetRepository<Project>()
                .GetQueryable()
                .Include(p => p.ProjectRequirements)
                .AsQueryable();

            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            var project = await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (project == null)
            {
                throw new NotFoundAppException("Project not found.");
            }

            return project;
        }

        private static void ValidateProject(
            string name,
            DateOnly startDate,
            DateOnly endDate,
            ProjectPriority priority,
            ProjectStatus status,
            decimal? estimatedEffort)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new AppException("Project name is required.");
            }

            if (endDate < startDate)
            {
                throw new AppException("End date must be greater than or equal to start date.");
            }

            if (!Enum.IsDefined(priority))
            {
                throw new AppException("Priority must be Low, Medium, or High.");
            }

            if (!Enum.IsDefined(status))
            {
                throw new AppException("Status is invalid.");
            }

            if (estimatedEffort.HasValue && estimatedEffort.Value <= 0)
            {
                throw new AppException("Estimated effort must be greater than 0.");
            }
        }

        private static ProjectResponse Map(Project project)
        {
            return new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Priority = project.Priority,
                Status = project.Status,
                EstimatedEffort = project.EstimatedEffort,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt,
                RequirementCount = project.ProjectRequirements?.Count ?? 0
            };
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
