using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartSlot.DataTier.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WeeklyCapacityHours = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 40.00m),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.CheckConstraint("CK_Employees_Status", "[Status] IN (N'Active', N'Inactive')");
                    table.CheckConstraint("CK_Employees_WeeklyCapacityHours", "[WeeklyCapacityHours] > 0 AND [WeeklyCapacityHours] <= 168");
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EstimatedEffort = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.CheckConstraint("CK_Projects_DateRange", "[StartDate] <= [EndDate]");
                    table.CheckConstraint("CK_Projects_EstimatedEffort", "[EstimatedEffort] IS NULL OR [EstimatedEffort] > 0");
                    table.CheckConstraint("CK_Projects_Priority", "[Priority] IN (N'Low', N'Medium', N'High')");
                    table.CheckConstraint("CK_Projects_Status", "[Status] IN (N'Draft', N'Planning', N'Active', N'Completed', N'Cancelled')");
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.CheckConstraint("CK_Users_Role", "[Role] IN (N'Manager', N'Admin')");
                    table.CheckConstraint("CK_Users_Status", "[Status] IN (N'Active', N'Inactive')");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAvailabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    UnavailableHoursPerWeek = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAvailabilities", x => x.Id);
                    table.CheckConstraint("CK_EmployeeAvailabilities_DateRange", "[StartDate] <= [EndDate]");
                    table.CheckConstraint("CK_EmployeeAvailabilities_UnavailableHoursPerWeek", "[UnavailableHoursPerWeek] > 0 AND [UnavailableHoursPerWeek] <= 168");
                    table.ForeignKey(
                        name: "FK_EmployeeAvailabilities_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RequiredHeadcount = table.Column<int>(type: "int", nullable: false),
                    RequiredHoursPerWeek = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    MinExperienceYears = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectRequirements", x => x.Id);
                    table.CheckConstraint("CK_ProjectRequirements_MinExperienceYears", "[MinExperienceYears] >= 0");
                    table.CheckConstraint("CK_ProjectRequirements_RequiredHeadcount", "[RequiredHeadcount] > 0");
                    table.CheckConstraint("CK_ProjectRequirements_RequiredHoursPerWeek", "[RequiredHoursPerWeek] > 0");
                    table.ForeignKey(
                        name: "FK_ProjectRequirements_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecommendationRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    AlgorithmVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InputSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecommendationRuns", x => x.Id);
                    table.CheckConstraint("CK_RecommendationRuns_Status", "[Status] IN (N'Completed', N'Failed')");
                    table.ForeignKey(
                        name: "FK_RecommendationRuns_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    ProficiencyLevel = table.Column<int>(type: "int", nullable: false),
                    YearsOfExperience = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSkills", x => x.Id);
                    table.CheckConstraint("CK_EmployeeSkills_ProficiencyLevel", "[ProficiencyLevel] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_EmployeeSkills_YearsOfExperience", "[YearsOfExperience] >= 0");
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequirementSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectRequirementId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    RequiredLevel = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequirementSkills", x => x.Id);
                    table.CheckConstraint("CK_RequirementSkills_RequiredLevel", "[RequiredLevel] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_RequirementSkills_Weight", "[Weight] > 0 AND [Weight] <= 100");
                    table.ForeignKey(
                        name: "FK_RequirementSkills_ProjectRequirements_ProjectRequirementId",
                        column: x => x.ProjectRequirementId,
                        principalTable: "ProjectRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RequirementSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeamRecommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecommendationRunId = table.Column<int>(type: "int", nullable: false),
                    ParentRecommendationId = table.Column<int>(type: "int", nullable: true),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    IsPartialTeam = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TotalScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    AverageIndividualScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    WorkloadBalanceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamRecommendations", x => x.Id);
                    table.CheckConstraint("CK_TeamRecommendations_AverageIndividualScore", "[AverageIndividualScore] >= 0 AND [AverageIndividualScore] <= 100");
                    table.CheckConstraint("CK_TeamRecommendations_Rank", "[Rank] > 0");
                    table.CheckConstraint("CK_TeamRecommendations_Status", "[Status] IN (N'Suggested', N'Approved', N'Rejected', N'Modified')");
                    table.CheckConstraint("CK_TeamRecommendations_TotalScore", "[TotalScore] >= 0 AND [TotalScore] <= 100");
                    table.CheckConstraint("CK_TeamRecommendations_WorkloadBalanceScore", "[WorkloadBalanceScore] >= 0 AND [WorkloadBalanceScore] <= 100");
                    table.ForeignKey(
                        name: "FK_TeamRecommendations_RecommendationRuns_RecommendationRunId",
                        column: x => x.RecommendationRunId,
                        principalTable: "RecommendationRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeamRecommendations_TeamRecommendations_ParentRecommendationId",
                        column: x => x.ParentRecommendationId,
                        principalTable: "TeamRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssignmentDecisions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamRecommendationId = table.Column<int>(type: "int", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentDecisions", x => x.Id);
                    table.CheckConstraint("CK_AssignmentDecisions_Decision", "[Decision] IN (N'Approved', N'Rejected', N'Modified')");
                    table.ForeignKey(
                        name: "FK_AssignmentDecisions_TeamRecommendations_TeamRecommendationId",
                        column: x => x.TeamRecommendationId,
                        principalTable: "TeamRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignmentDecisions_Users_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ProjectRequirementId = table.Column<int>(type: "int", nullable: false),
                    TeamRecommendationId = table.Column<int>(type: "int", nullable: true),
                    AllocatedHoursPerWeek = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectAssignments", x => x.Id);
                    table.CheckConstraint("CK_ProjectAssignments_AllocatedHoursPerWeek", "[AllocatedHoursPerWeek] > 0");
                    table.CheckConstraint("CK_ProjectAssignments_DateRange", "[StartDate] <= [EndDate]");
                    table.CheckConstraint("CK_ProjectAssignments_Status", "[Status] IN (N'Proposed', N'Confirmed', N'Cancelled')");
                    table.ForeignKey(
                        name: "FK_ProjectAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectAssignments_ProjectRequirements_ProjectRequirementId",
                        column: x => x.ProjectRequirementId,
                        principalTable: "ProjectRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectAssignments_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectAssignments_TeamRecommendations_TeamRecommendationId",
                        column: x => x.TeamRecommendationId,
                        principalTable: "TeamRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecommendationMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamRecommendationId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ProjectRequirementId = table.Column<int>(type: "int", nullable: false),
                    AllocatedHoursPerWeek = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PeakUtilization = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IndividualScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SkillScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    AvailabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ExperienceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DeadlineScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecommendationMembers", x => x.Id);
                    table.CheckConstraint("CK_RecommendationMembers_AllocatedHoursPerWeek", "[AllocatedHoursPerWeek] > 0");
                    table.CheckConstraint("CK_RecommendationMembers_AvailabilityScore", "[AvailabilityScore] >= 0 AND [AvailabilityScore] <= 100");
                    table.CheckConstraint("CK_RecommendationMembers_DeadlineScore", "[DeadlineScore] >= 0 AND [DeadlineScore] <= 100");
                    table.CheckConstraint("CK_RecommendationMembers_ExperienceScore", "[ExperienceScore] >= 0 AND [ExperienceScore] <= 100");
                    table.CheckConstraint("CK_RecommendationMembers_IndividualScore", "[IndividualScore] >= 0 AND [IndividualScore] <= 100");
                    table.CheckConstraint("CK_RecommendationMembers_PeakUtilization", "[PeakUtilization] >= 0 AND [PeakUtilization] <= 100");
                    table.CheckConstraint("CK_RecommendationMembers_SkillScore", "[SkillScore] >= 0 AND [SkillScore] <= 100");
                    table.ForeignKey(
                        name: "FK_RecommendationMembers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecommendationMembers_ProjectRequirements_ProjectRequirementId",
                        column: x => x.ProjectRequirementId,
                        principalTable: "ProjectRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecommendationMembers_TeamRecommendations_TeamRecommendationId",
                        column: x => x.TeamRecommendationId,
                        principalTable: "TeamRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "Role", "Status" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "manager@smartslot.local", "Default Project Manager", "Manager", "Active" });

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentDecisions_ManagerId",
                table: "AssignmentDecisions",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentDecisions_TeamRecommendationId",
                table: "AssignmentDecisions",
                column: "TeamRecommendationId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAvailabilities_Emp_Dates",
                table: "EmployeeAvailabilities",
                columns: new[] { "EmployeeId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Status",
                table: "Employees",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UQ_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_SkillId",
                table: "EmployeeSkills",
                columns: new[] { "SkillId", "ProficiencyLevel" });

            migrationBuilder.CreateIndex(
                name: "UQ_EmployeeSkills_EmployeeId_SkillId",
                table: "EmployeeSkills",
                columns: new[] { "EmployeeId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectAssignments_Emp_Status_Dates",
                table: "ProjectAssignments",
                columns: new[] { "EmployeeId", "Status", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectAssignments_Project_Status",
                table: "ProjectAssignments",
                columns: new[] { "ProjectId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectAssignments_ProjectRequirementId",
                table: "ProjectAssignments",
                column: "ProjectRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectAssignments_TeamRecommendationId",
                table: "ProjectAssignments",
                column: "TeamRecommendationId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProjectRequirements_ProjectId_RoleName",
                table: "ProjectRequirements",
                columns: new[] { "ProjectId", "RoleName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecommendationMembers_EmployeeId",
                table: "RecommendationMembers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecommendationMembers_ProjectRequirementId",
                table: "RecommendationMembers",
                column: "ProjectRequirementId");

            migrationBuilder.CreateIndex(
                name: "UQ_RecommendationMembers_RecommendationId_EmployeeId",
                table: "RecommendationMembers",
                columns: new[] { "TeamRecommendationId", "EmployeeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecommendationRuns_Project_CreatedAt",
                table: "RecommendationRuns",
                columns: new[] { "ProjectId", "CreatedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_RequirementSkills_SkillId",
                table: "RequirementSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "UQ_RequirementSkills_RequirementId_SkillId",
                table: "RequirementSkills",
                columns: new[] { "ProjectRequirementId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Skills_Name",
                table: "Skills",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeamRecommendations_ParentRecommendationId",
                table: "TeamRecommendations",
                column: "ParentRecommendationId");

            migrationBuilder.CreateIndex(
                name: "UQ_TeamRecommendations_Run_Partial_Rank",
                table: "TeamRecommendations",
                columns: new[] { "RecommendationRunId", "IsPartialTeam", "Rank" },
                unique: true,
                filter: "[ParentRecommendationId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssignmentDecisions");

            migrationBuilder.DropTable(
                name: "EmployeeAvailabilities");

            migrationBuilder.DropTable(
                name: "EmployeeSkills");

            migrationBuilder.DropTable(
                name: "ProjectAssignments");

            migrationBuilder.DropTable(
                name: "RecommendationMembers");

            migrationBuilder.DropTable(
                name: "RequirementSkills");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "TeamRecommendations");

            migrationBuilder.DropTable(
                name: "ProjectRequirements");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "RecommendationRuns");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
