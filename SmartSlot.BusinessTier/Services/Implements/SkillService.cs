using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Skills;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class SkillService : ISkillService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SkillService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResponse<SkillResponse>> GetListAsync(
            string? category,
            int page,
            int size,
            CancellationToken cancellationToken = default)
        {
            (page, size) = PagingHelper.Normalize(page, size);
            var normalizedCategory = string.IsNullOrWhiteSpace(category) ? null : category.Trim();

            var paging = await _unitOfWork.GetRepository<Skill>().GetPagingListAsync(
                predicate: normalizedCategory == null ? null : s => s.Category == normalizedCategory,
                orderBy: q => q.OrderBy(s => s.Category).ThenBy(s => s.Name),
                page: page,
                size: size,
                cancellationToken: cancellationToken);

            return new PagedResponse<SkillResponse>
            {
                Page = paging.Page,
                Size = paging.Size,
                Total = paging.Total,
                TotalPages = paging.TotalPages,
                Items = paging.Items.Select(Map).ToList()
            };
        }

        public async Task<SkillResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var skill = await GetSkillAsync(id, asNoTracking: true, cancellationToken);
            return Map(skill);
        }

        public async Task<SkillResponse> CreateAsync(
            CreateSkillRequest request,
            CancellationToken cancellationToken = default)
        {
            var name = NormalizeRequired(request.Name, "Skill name");
            await EnsureNameUniqueAsync(name, excludeId: null, cancellationToken);

            var skill = new Skill
            {
                Name = name,
                Category = NormalizeRequired(request.Category, "Skill category"),
                Description = NormalizeOptional(request.Description)
            };

            await _unitOfWork.GetRepository<Skill>().InsertAsync(skill, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(skill);
        }

        public async Task<SkillResponse> UpdateAsync(
            int id,
            UpdateSkillRequest request,
            CancellationToken cancellationToken = default)
        {
            var skill = await GetSkillAsync(id, asNoTracking: false, cancellationToken);
            var name = NormalizeRequired(request.Name, "Skill name");
            await EnsureNameUniqueAsync(name, excludeId: id, cancellationToken);

            skill.Name = name;
            skill.Category = NormalizeRequired(request.Category, "Skill category");
            skill.Description = NormalizeOptional(request.Description);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(skill);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var skill = await GetSkillAsync(id, asNoTracking: false, cancellationToken);

            var usedByEmployee = await _unitOfWork
                .GetRepository<EmployeeSkill>()
                .AnyAsync(es => es.SkillId == id, cancellationToken);
            var usedByRequirement = await _unitOfWork
                .GetRepository<RequirementSkill>()
                .AnyAsync(rs => rs.SkillId == id, cancellationToken);

            if (usedByEmployee || usedByRequirement)
            {
                throw new ConflictAppException("Cannot delete a skill that is used by employees or requirements.");
            }

            _unitOfWork.GetRepository<Skill>().Delete(skill);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task<Skill> GetSkillAsync(int id, bool asNoTracking, CancellationToken cancellationToken)
        {
            var skill = await _unitOfWork.GetRepository<Skill>().FirstOrDefaultAsync(
                predicate: s => s.Id == id,
                asNoTracking: asNoTracking,
                cancellationToken: cancellationToken);

            if (skill == null)
            {
                throw new NotFoundAppException("Skill not found.");
            }

            return skill;
        }

        private async Task EnsureNameUniqueAsync(string name, int? excludeId, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.GetRepository<Skill>().AnyAsync(
                s => s.Name == name && (!excludeId.HasValue || s.Id != excludeId.Value),
                cancellationToken);

            if (exists)
            {
                throw new ConflictAppException("Skill name already exists.");
            }
        }

        private static SkillResponse Map(Skill skill)
        {
            return new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Category = skill.Category,
                Description = skill.Description
            };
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

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
