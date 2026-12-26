using Microsoft.EntityFrameworkCore;

namespace SmartSlot.DataTier.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users => Set<User>();
        public virtual DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
        public virtual DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public virtual DbSet<Employee> Employees => Set<Employee>();
        public virtual DbSet<Skill> Skills => Set<Skill>();
        public virtual DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();
        public virtual DbSet<Project> Projects => Set<Project>();
        public virtual DbSet<ProjectRequirement> ProjectRequirements => Set<ProjectRequirement>();
        public virtual DbSet<RequirementSkill> RequirementSkills => Set<RequirementSkill>();
        public virtual DbSet<EmployeeAvailability> EmployeeAvailabilities => Set<EmployeeAvailability>();
        public virtual DbSet<ProjectAssignment> ProjectAssignments => Set<ProjectAssignment>();
        public virtual DbSet<RecommendationRun> RecommendationRuns => Set<RecommendationRun>();
        public virtual DbSet<TeamRecommendation> TeamRecommendations => Set<TeamRecommendation>();
        public virtual DbSet<RecommendationMember> RecommendationMembers => Set<RecommendationMember>();
        public virtual DbSet<AssignmentDecision> AssignmentDecisions => Set<AssignmentDecision>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
