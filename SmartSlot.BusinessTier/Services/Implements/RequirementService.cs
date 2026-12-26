using Microsoft.EntityFrameworkCore;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Requirements;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class RequirementService : IRequirementService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RequirementService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IList<RequirementResponse>> GetByProjectAsync(
            int projectId,
            CancellationToken cancellationToken = default)
        {
            await EnsureProjectExistsAsync(projectId, cancellationToken);

            var requirements = await QueryRequirements()
                .Where(r => r.ProjectId == projectId)
                .OrderBy(r => r.RoleName)
                .ToListAsync(cancellationToken);

            return requirements.Select(Map).ToList();
        }

        public async Task<RequirementResponse> CreateAsync(
            int projectId,
            CreateRequirementRequest request,
            CancellationToken cancellationToken = default)
        {
            var project = await GetProjectForEditAsync(projectId, cancellationToken);
            await ValidateRequirementAsync(projectId, request.RoleName, request.Skills, excludeRequirementId: null, cancellationToken);

            var requirement = new ProjectRequirement
            {
                ProjectId = projectId,
                RoleName = request.RoleName.Trim(),
                RequiredHeadcount = request.RequiredHeadcount,
                RequiredHoursPerWeek = request.RequiredHoursPerWeek,
                MinExperienceYears = request.MinExperienceYears,
                IsMandatory = request.IsMandatory
            };

            foreach (var skill in DistinctSkills(request.Skills))
            {
                requirement.RequirementSkills.Add(new RequirementSkill
                {
                    SkillId = skill.SkillId,
                    RequiredLevel = skill.RequiredLevel,
                    Weight = skill.Weight,
                    IsMandatory = skill.IsMandatory
                });
            }

            await _unitOfWork.GetRepository<ProjectRequirement>().InsertAsync(requirement, cancellationToken);

            if (project.Status == ProjectStatus.Draft)
            {
                project.Status = ProjectStatus.Planning;
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return await GetRequirementResponseAsync(requirement.Id, cancellationToken);
        }

        public async Task<RequirementResponse> UpdateAsync(
            int id,
            UpdateRequirementRequest request,
            CancellationToken cancellationToken = default)
        {
            var requirement = await GetRequirementForEditAsync(id, cancellationToken);
            await EnsureProjectEditableAsync(requirement.ProjectId, cancellationToken);
            await ValidateRequirementAsync(
                requirement.ProjectId,
                request.RoleName,
                request.Skills,
                excludeRequirementId: id,
                cancellationToken);

            requirement.RoleName = request.RoleName.Trim();
            requirement.RequiredHeadcount = request.RequiredHeadcount;
            requirement.RequiredHoursPerWeek = request.RequiredHoursPerWeek;
            requirement.MinExperienceYears = request.MinExperienceYears;
            requirement.IsMandatory = request.IsMandatory;

            _unitOfWork.GetRepository<RequirementSkill>().DeleteRange(requirement.RequirementSkills);
            requirement.RequirementSkills.Clear();

            foreach (var skill in DistinctSkills(request.Skills))
            {
                requirement.RequirementSkills.Add(new RequirementSkill
                {
                    ProjectRequirementId = requirement.Id,
                    SkillId = skill.SkillId,
                    RequiredLevel = skill.RequiredLevel,
                    Weight = skill.Weight,
                    IsMandatory = skill.IsMandatory
                });
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return await GetRequirementResponseAsync(requirement.Id, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var requirement = await GetRequirementForEditAsync(id, cancellationToken);
            await EnsureProjectEditableAsync(requirement.ProjectId, cancellationToken);

            var hasAssignment = await _unitOfWork
                .GetRepository<ProjectAssignment>()
                .AnyAsync(a => a.ProjectRequirementId == id, cancellationToken);
            var hasRecommendation = await _unitOfWork
                .GetRepository<RecommendationMember>()
                .AnyAsync(m => m.ProjectRequirementId == id, cancellationToken);

            if (hasAssignment || hasRecommendation)
            {
                throw new ConflictAppException("Cannot delete a requirement that already has recommendation or assignment.");
            }

            _unitOfWork.GetRepository<ProjectRequirement>().Delete(requirement);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private IQueryable<ProjectRequirement> QueryRequirements()
        {
            return _unitOfWork.GetRepository<ProjectRequirement>()
                .GetQueryable()
                .AsNoTracking()
                .Include(r => r.RequirementSkills)
                .ThenInclude(rs => rs.Skill);
        }

        private async Task<RequirementResponse> GetRequirementResponseAsync(int id, CancellationToken cancellationToken)
        {
            var requirement = await QueryRequirements().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
            if (requirement == null)
            {
                throw new NotFoundAppException("Requirement not found.");
            }

            return Map(requirement);
        }

        private async Task EnsureProjectExistsAsync(int projectId, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.GetRepository<Project>().AnyAsync(p => p.Id == projectId, cancellationToken);
            if (!exists)
            {
                throw new NotFoundAppException("Project not found.");
            }
        }

        private async Task<Project> GetProjectForEditAsync(int projectId, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.GetRepository<Project>().FirstOrDefaultAsync(
                predicate: p => p.Id == projectId,
                asNoTracking: false,
                cancellationToken: cancellationToken);

            if (project == null)
            {
                throw new NotFoundAppException("Project not found.");
            }

            EnsureProjectEditable(project);
            return project;
        }

        private async Task EnsureProjectEditableAsync(int projectId, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.GetRepository<Project>().FirstOrDefaultAsync(
                predicate: p => p.Id == projectId,
                asNoTracking: true,
                cancellationToken: cancellationToken);

            if (project == null)
            {
                throw new NotFoundAppException("Project not found.");
            }

            EnsureProjectEditable(project);
        }

        private static void EnsureProjectEditable(Project project)
        {
            if (project.Status is ProjectStatus.Completed or ProjectStatus.Cancelled)
            {
                throw new AppException("Cannot change requirements of a completed or cancelled project.");
            }
        }

        private async Task<ProjectRequirement> GetRequirementForEditAsync(int id, CancellationToken cancellationToken)
        {
            var requirement = await _unitOfWork.GetRepository<ProjectRequirement>()
                .GetQueryable()
                .Include(r => r.RequirementSkills)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (requirement == null)
            {
                throw new NotFoundAppException("Requirement not found.");
            }

            return requirement;
        }

        private async Task ValidateRequirementAsync(
            int projectId,
            string roleName,
            List<RequirementSkillRequest> skills,
            int? excludeRequirementId,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new AppException("Role name is required.");
            }

            var normalizedRole = roleName.Trim();
            var duplicatedRole = await _unitOfWork.GetRepository<ProjectRequirement>().AnyAsync(
                r => r.ProjectId == projectId &&
                     r.RoleName == normalizedRole &&
                     (!excludeRequirementId.HasValue || r.Id != excludeRequirementId.Value),
                cancellationToken);

            if (duplicatedRole)
            {
                throw new ConflictAppException("Role name already exists in this project.");
            }

            if (skills == null || skills.Count == 0)
            {
                throw new AppException("At least one skill is required.");
            }

            var distinctSkills = DistinctSkills(skills).ToList();
            var weightSum = distinctSkills.Sum(s => s.Weight);
            if (Math.Abs(weightSum - 100m) > 0.01m)
            {
                throw new AppException("The total skill weight must equal 100.");
            }

            var skillIds = distinctSkills.Select(s => s.SkillId).ToList();
            var existingCount = await _unitOfWork.GetRepository<Skill>()
                .GetQueryable()
                .CountAsync(s => skillIds.Contains(s.Id), cancellationToken);

            if (existingCount != skillIds.Count)
            {
                throw new AppException("One or more skills do not exist.");
            }
        }

        private static IEnumerable<RequirementSkillRequest> DistinctSkills(IEnumerable<RequirementSkillRequest> skills)
        {
            return skills.GroupBy(s => s.SkillId).Select(g => g.Last());
        }

        private static RequirementResponse Map(ProjectRequirement requirement)
        {
            return new RequirementResponse
            {
                Id = requirement.Id,
                ProjectId = requirement.ProjectId,
                RoleName = requirement.RoleName,
                RequiredHeadcount = requirement.RequiredHeadcount,
                RequiredHoursPerWeek = requirement.RequiredHoursPerWeek,
                MinExperienceYears = requirement.MinExperienceYears,
                IsMandatory = requirement.IsMandatory,
                Skills = requirement.RequirementSkills
                    .OrderByDescending(s => s.Weight)
                    .ThenBy(s => s.Skill.Name)
                    .Select(s => new RequirementSkillResponse
                    {
                        SkillId = s.SkillId,
                        SkillName = s.Skill?.Name ?? string.Empty,
                        Category = s.Skill?.Category ?? string.Empty,
                        RequiredLevel = s.RequiredLevel,
                        Weight = s.Weight,
                        IsMandatory = s.IsMandatory
                    })
                    .ToList()
            };
        }
    }
}
