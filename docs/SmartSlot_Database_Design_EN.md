# SmartSlot – Database Design

English version of `SmartSlot_Database_Design.md`.

**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core (Code First, .NET 10)

This document describes the 15 main business tables, fields, relationships, constraints, delete behavior, and indexes for SmartSlot.

---

## 1. User, Employee & Skills Management

### 1.1 Users
Stores login accounts for Project Manager / Admin. `Employees` are not used for login. Passwords are stored only as `PasswordHash` (BCrypt), never as plain text. The default demo password is `test123`.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | User ID |
| FullName | NVARCHAR(150) | NOT NULL | Full name |
| Email | NVARCHAR(150) | NOT NULL | Login email (UNIQUE) |
| PasswordHash | NVARCHAR(255) | NOT NULL | BCrypt hash of the password |
| Role | NVARCHAR(30) | NOT NULL | Manager / Admin |
| Status | NVARCHAR(30) | NOT NULL | Active / Inactive |
| FailedLoginCount | INT | NOT NULL | Consecutive failed login count (default `0`) |
| LockoutEndAt | DATETIME2 | NULL | Temporary lockout end time (UTC) |
| LastLoginAt | DATETIME2 | NULL | Most recent successful login (UTC) |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |
| UpdatedAt | DATETIME2 | NULL | Updated at (UTC) |

**Default seed:**
- `Id = 1`, `manager@smartslot.local`, Role `Manager`, password `test123`
- `Id = 2`, `admin@smartslot.local`, Role `Admin`, password `test123`

### 1.1.1 PasswordResetTokens
Stores password-reset tokens for the Forgot Password flow. Only the token hash is stored, never the raw token.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Token ID |
| UserId | INT (FK) | NOT NULL | References `Users.Id` |
| TokenHash | NVARCHAR(255) | NOT NULL | Hash of the reset token (UNIQUE) |
| ExpiresAt | DATETIME2 | NOT NULL | Expiration time (UTC) |
| UsedAt | DATETIME2 | NULL | Time used (UTC); `NULL` = unused |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |

### 1.1.2 RefreshTokens
Stores refresh tokens to keep a login session and support logout / session revoke. Only the token hash is stored.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Token ID |
| UserId | INT (FK) | NOT NULL | References `Users.Id` |
| TokenHash | NVARCHAR(255) | NOT NULL | Hash of the refresh token (UNIQUE) |
| ExpiresAt | DATETIME2 | NOT NULL | Expiration time (UTC) |
| RevokedAt | DATETIME2 | NULL | Revoke time (UTC); `NULL` = still valid |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |

**Relationships:**
- `Users` 1–N `PasswordResetTokens`
- `Users` 1–N `RefreshTokens`

### 1.2 Employees
Stores employee records. `AvailableHours` and `Utilization` are not stored as fixed values because they are calculated weekly from `ProjectAssignments` and `EmployeeAvailabilities`.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Employee ID |
| FullName | NVARCHAR(150) | NOT NULL | Full name |
| Email | NVARCHAR(150) | NOT NULL | Email (UNIQUE) |
| Department | NVARCHAR(100) | NOT NULL | Department |
| JobTitle | NVARCHAR(100) | NOT NULL | Job title |
| WeeklyCapacityHours | DECIMAL(5,2) | NOT NULL | Standard weekly working hours (default 40.00) |
| Status | NVARCHAR(30) | NOT NULL | Active / Inactive |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |
| UpdatedAt | DATETIME2 | NULL | Updated at (UTC) |

### 1.3 Skills
Shared skill catalog for the system.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Skill ID |
| Name | NVARCHAR(100) | NOT NULL | Skill name (UNIQUE) |
| Category | NVARCHAR(100) | NOT NULL | Skill group (Backend, Frontend, QA, BA, ...) |
| Description | NVARCHAR(500) | NULL | Description |

### 1.4 EmployeeSkills
Links employees to skills and stores proficiency and experience.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| EmployeeId | INT (FK) | NOT NULL | References `Employees.Id` |
| SkillId | INT (FK) | NOT NULL | References `Skills.Id` |
| ProficiencyLevel | INT | NOT NULL | Level from 1–5 |
| YearsOfExperience | DECIMAL(4,1) | NOT NULL | Years of experience |

**Relationships:**
- `Employees` 1–N `EmployeeSkills`
- `Skills` 1–N `EmployeeSkills`
- `Employees` and `Skills` have an N–N relationship through `EmployeeSkills`

---

## 2. Project & Requirements Management

### 2.1 Projects
Stores projects that need staffing.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Project ID |
| Name | NVARCHAR(200) | NOT NULL | Project name |
| Description | NVARCHAR(MAX) | NULL | Project description |
| StartDate | DATE | NOT NULL | Start date |
| EndDate | DATE | NOT NULL | End date |
| Priority | NVARCHAR(30) | NOT NULL | Low / Medium / High |
| Status | NVARCHAR(30) | NOT NULL | Draft / Planning / Active / Completed / Cancelled |
| EstimatedEffort | DECIMAL(10,2) | NULL | Estimated total effort (hours) |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |
| UpdatedAt | DATETIME2 | NULL | Updated at (UTC) |

### 2.2 ProjectRequirements
Stores roles, headcount, and time needed for each project.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Requirement ID |
| ProjectId | INT (FK) | NOT NULL | References `Projects.Id` |
| RoleName | NVARCHAR(100) | NOT NULL | Role to staff |
| RequiredHeadcount | INT | NOT NULL | Number of people needed |
| RequiredHoursPerWeek | DECIMAL(5,2) | NOT NULL | Hours per week for each person |
| MinExperienceYears | DECIMAL(4,1) | NOT NULL | Minimum experience |
| IsMandatory | BIT | NOT NULL | Mandatory role (default `1`) |

### 2.3 RequirementSkills
Stores required skills for each project role.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| ProjectRequirementId | INT (FK) | NOT NULL | References `ProjectRequirements.Id` |
| SkillId | INT (FK) | NOT NULL | References `Skills.Id` |
| RequiredLevel | INT | NOT NULL | Required level from 1–5 |
| Weight | DECIMAL(5,2) | NOT NULL | Skill weight (%) |
| IsMandatory | BIT | NOT NULL | Mandatory skill |

**Relationships:**
- `Projects` 1–N `ProjectRequirements`
- `ProjectRequirements` 1–N `RequirementSkills`
- `Skills` 1–N `RequirementSkills`
- `ProjectRequirements` and `Skills` have an N–N relationship through `RequirementSkills`

---

## 3. Resource Availability & Workload

### 3.1 EmployeeAvailabilities
Stores periods when an employee cannot work (leave, training, fixed busy time, and similar).

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| EmployeeId | INT (FK) | NOT NULL | References `Employees.Id` |
| StartDate | DATE | NOT NULL | Start date |
| EndDate | DATE | NOT NULL | End date |
| UnavailableHoursPerWeek | DECIMAL(5,2) | NOT NULL | Unavailable hours per week |
| Reason | NVARCHAR(255) | NULL | Reason |

### 3.2 ProjectAssignments
Stores employees assigned to a project and the committed weekly hours.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Assignment ID |
| ProjectId | INT (FK) | NOT NULL | References `Projects.Id` |
| EmployeeId | INT (FK) | NOT NULL | References `Employees.Id` |
| ProjectRequirementId | INT (FK) | NOT NULL | References `ProjectRequirements.Id` |
| TeamRecommendationId | INT (FK) | NULL | References `TeamRecommendations.Id` (`NULL` for Manual Assignment) |
| AllocatedHoursPerWeek | DECIMAL(5,2) | NOT NULL | Allocated hours per week |
| StartDate | DATE | NOT NULL | Start date |
| EndDate | DATE | NOT NULL | End date |
| Status | NVARCHAR(30) | NOT NULL | Proposed / Confirmed / Cancelled |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |
| UpdatedAt | DATETIME2 | NULL | Updated at (UTC) |

**Relationships:**
- `Employees` 1–N `EmployeeAvailabilities`
- `Employees` 1–N `ProjectAssignments`
- `Projects` 1–N `ProjectAssignments`
- `ProjectRequirements` 1–N `ProjectAssignments`
- `TeamRecommendations` 1–N `ProjectAssignments` (optional)

**Workload rule:** Only assignments with status `Confirmed` count toward `CommittedHours`.

---

## 4. Recommendation Engine

### 4.1 RecommendationRuns
Stores each time the system runs the team-recommendation algorithm for a project.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Run ID |
| ProjectId | INT (FK) | NOT NULL | References `Projects.Id` |
| AlgorithmVersion | NVARCHAR(50) | NOT NULL | Algorithm version (for example `v1.0.0`) |
| CreatedAt | DATETIME2 | NOT NULL | Run time (UTC) |
| Status | NVARCHAR(30) | NOT NULL | Completed / Failed |
| InputSnapshot | NVARCHAR(MAX) | NOT NULL | JSON snapshot of project requirements, weight configuration, and Top-K parameters at run time |

### 4.2 TeamRecommendations
Stores teams suggested in one run, including teams adjusted by the Manager (the original suggestion is not overwritten).

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Recommendation ID |
| RecommendationRunId | INT (FK) | NOT NULL | References `RecommendationRuns.Id` |
| ParentRecommendationId | INT (FK) | NULL | References `TeamRecommendations.Id` (set only when created from `Adjust/Modify`) |
| Rank | INT | NOT NULL | Team rank (1, 2, 3...) within the same Complete/Partial group |
| IsPartialTeam | BIT | NOT NULL | `0` = complete team with full headcount; `1` = Partial Team (not ranked with complete teams) |
| TotalScore | DECIMAL(5,2) | NOT NULL | Overall score (`TeamScore`) |
| AverageIndividualScore | DECIMAL(5,2) | NOT NULL | Average individual score (`M`) |
| WorkloadBalanceScore | DECIMAL(5,2) | NOT NULL | Workload balance score (`W`) |
| Explanation | NVARCHAR(MAX) | NULL | Suggestion explanation (Algorithmic / AI) |
| Status | NVARCHAR(30) | NOT NULL | Suggested / Approved / Rejected / Modified |
| CreatedAt | DATETIME2 | NOT NULL | Created at (UTC) |

### 4.3 RecommendationMembers
Stores members, planned allocated hours, and the score breakdown for each person in a suggested team.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| TeamRecommendationId | INT (FK) | NOT NULL | References `TeamRecommendations.Id` |
| EmployeeId | INT (FK) | NOT NULL | References `Employees.Id` |
| ProjectRequirementId | INT (FK) | NOT NULL | References `ProjectRequirements.Id` |
| AllocatedHoursPerWeek | DECIMAL(5,2) | NOT NULL | Snapshot of planned hours/week at suggestion time |
| PeakUtilization | DECIMAL(5,2) | NOT NULL | Highest utilization (%) across project weeks if assigned |
| IndividualScore | DECIMAL(5,2) | NOT NULL | Individual score (0–100) |
| SkillScore | DECIMAL(5,2) | NOT NULL | Skill score `S` (0–100) |
| AvailabilityScore | DECIMAL(5,2) | NOT NULL | Availability score `A` (0–100) |
| ExperienceScore | DECIMAL(5,2) | NOT NULL | Experience score `E` (0–100) |
| DeadlineScore | DECIMAL(5,2) | NOT NULL | Deadline-fit score `D` (0–100) |

**Relationships:**
- `Projects` 1–N `RecommendationRuns`
- `RecommendationRuns` 1–N `TeamRecommendations`
- `TeamRecommendations` 1–N `TeamRecommendations` (self-referencing through `ParentRecommendationId`)
- `TeamRecommendations` 1–N `RecommendationMembers`
- `Employees` 1–N `RecommendationMembers`
- `ProjectRequirements` 1–N `RecommendationMembers`

---

## 5. Manager Decision

### 5.1 AssignmentDecisions
Stores the Manager's decision history for each suggested team.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Decision ID |
| TeamRecommendationId | INT (FK) | NOT NULL | References `TeamRecommendations.Id` |
| ManagerId | INT (FK) | NOT NULL | References `Users.Id` |
| Decision | NVARCHAR(30) | NOT NULL | Approved / Rejected / Modified |
| Note | NVARCHAR(MAX) | NULL | Manager reason / note |
| CreatedAt | DATETIME2 | NOT NULL | Decision time (UTC) |

**Relationships:**
- `TeamRecommendations` 1–N `AssignmentDecisions`
- `Users` 1–N `AssignmentDecisions`

`ManagerId` references `Users.Id` of the signed-in account.

---

## 6. Relationship & Delete Behavior summary (SQL Server / EF Core)

To avoid the **`may cause cycles or multiple cascade paths`** error on Microsoft SQL Server and to preserve audit history, every FK must set an explicit `DeleteBehavior` in EF Core Fluent API:

| Parent table | Child table | Foreign Key | Relationship | EF Core DeleteBehavior |
|---|---|---|---|---|
| Employees | EmployeeSkills | `EmployeeId` | 1–N | `Cascade` |
| Skills | EmployeeSkills | `SkillId` | 1–N | `Restrict` |
| Projects | ProjectRequirements | `ProjectId` | 1–N | `Restrict` |
| ProjectRequirements | RequirementSkills | `ProjectRequirementId` | 1–N | `Cascade` |
| Skills | RequirementSkills | `SkillId` | 1–N | `Restrict` |
| Employees | EmployeeAvailabilities | `EmployeeId` | 1–N | `Cascade` |
| Employees | ProjectAssignments | `EmployeeId` | 1–N | `Restrict` |
| Projects | ProjectAssignments | `ProjectId` | 1–N | `Restrict` |
| ProjectRequirements | ProjectAssignments | `ProjectRequirementId` | 1–N | `Restrict` |
| TeamRecommendations | ProjectAssignments | `TeamRecommendationId` | 1–N | `Restrict` |
| Projects | RecommendationRuns | `ProjectId` | 1–N | `Restrict` |
| RecommendationRuns | TeamRecommendations | `RecommendationRunId` | 1–N | `Cascade` |
| TeamRecommendations | TeamRecommendations | `ParentRecommendationId` | 1–N | `Restrict` |
| TeamRecommendations | RecommendationMembers | `TeamRecommendationId` | 1–N | `Cascade` |
| Employees | RecommendationMembers | `EmployeeId` | 1–N | `Restrict` |
| ProjectRequirements | RecommendationMembers | `ProjectRequirementId` | 1–N | `Restrict` |
| TeamRecommendations | AssignmentDecisions | `TeamRecommendationId` | 1–N | `Restrict` |
| Users | AssignmentDecisions | `ManagerId` | 1–N | `Restrict` |
| Users | PasswordResetTokens | `UserId` | 1–N | `Cascade` |
| Users | RefreshTokens | `UserId` | 1–N | `Cascade` |

**Delete note:** For `Employees`, `Projects`, and `Users`, the system prefers a status change (`Inactive` / `Cancelled`) over a hard delete once Assignments or Recommendations exist.

---

## 7. Database Constraints

### Unique Constraints
- `Users(Email)` — UNIQUE
- `PasswordResetTokens(TokenHash)` — UNIQUE
- `RefreshTokens(TokenHash)` — UNIQUE
- `Employees(Email)` — UNIQUE
- `Skills(Name)` — UNIQUE
- `EmployeeSkills(EmployeeId, SkillId)` — UNIQUE
- `RequirementSkills(ProjectRequirementId, SkillId)` — UNIQUE
- `ProjectRequirements(ProjectId, RoleName)` — UNIQUE *(role names cannot repeat within one project)*
- `RecommendationMembers(TeamRecommendationId, EmployeeId)` — UNIQUE *(one employee cannot appear more than once in the same TeamRecommendation while multi-role assignment is unsupported)*
- `TeamRecommendations(RecommendationRunId, IsPartialTeam, Rank)` — UNIQUE *(applies only to original rows `WHERE ParentRecommendationId IS NULL` through a Filtered Unique Index)*

### Check Constraints
- `Users.FailedLoginCount >= 0`
- `PasswordResetTokens.ExpiresAt > PasswordResetTokens.CreatedAt`
- `RefreshTokens.ExpiresAt > RefreshTokens.CreatedAt`
- `Employees.WeeklyCapacityHours > 0 AND WeeklyCapacityHours <= 168`
- `EmployeeSkills.ProficiencyLevel BETWEEN 1 AND 5`
- `EmployeeSkills.YearsOfExperience >= 0`
- `Projects.StartDate <= Projects.EndDate`
- `Projects.EstimatedEffort IS NULL OR Projects.EstimatedEffort > 0`
- `ProjectRequirements.RequiredHeadcount > 0`
- `ProjectRequirements.RequiredHoursPerWeek > 0`
- `ProjectRequirements.MinExperienceYears >= 0`
- `RequirementSkills.RequiredLevel BETWEEN 1 AND 5`
- `RequirementSkills.Weight > 0 AND Weight <= 100`
- `EmployeeAvailabilities.StartDate <= EmployeeAvailabilities.EndDate`
- `EmployeeAvailabilities.UnavailableHoursPerWeek > 0 AND UnavailableHoursPerWeek <= 168`
- `ProjectAssignments.StartDate <= ProjectAssignments.EndDate`
- `ProjectAssignments.AllocatedHoursPerWeek > 0`
- `TeamRecommendations.Rank > 0`
- Score columns (`TotalScore`, `AverageIndividualScore`, `WorkloadBalanceScore`, `IndividualScore`, `SkillScore`, `AvailabilityScore`, `ExperienceScore`, `DeadlineScore`) are in the range `0` to `100`
- `RecommendationMembers.AllocatedHoursPerWeek > 0` and `PeakUtilization` is in the range `0` to `100`
- String enum columns must belong to the valid value set:
  - `Users.Role` ∈ {`Manager`, `Admin`}
  - `Users.Status`, `Employees.Status` ∈ {`Active`, `Inactive`}
  - `Projects.Priority` ∈ {`Low`, `Medium`, `High`}
  - `Projects.Status` ∈ {`Draft`, `Planning`, `Active`, `Completed`, `Cancelled`}
  - `ProjectAssignments.Status` ∈ {`Proposed`, `Confirmed`, `Cancelled`}
  - `RecommendationRuns.Status` ∈ {`Completed`, `Failed`}
  - `TeamRecommendations.Status` ∈ {`Suggested`, `Approved`, `Rejected`, `Modified`}
  - `AssignmentDecisions.Decision` ∈ {`Approved`, `Rejected`, `Modified`}

### Application Layer Rules
- Passwords and tokens are never stored as plain text. Login matches `PasswordHash`; Forgot Password / Refresh Token store only the hash.
- An account with `Users.Status = Inactive` or still inside `LockoutEndAt` cannot log in.
- A reset token can be used only once (`UsedAt`) and must still be valid (`ExpiresAt`).
- **The total `Weight` of `RequirementSkills` in each `ProjectRequirement` must equal exactly `100%`**:
  - `POST /api/projects/{id}/requirements` and `PUT /api/requirements/{id}` receive the full `Skills` list in one payload (batch replace) and validate `Sum(Weight) == 100`.
  - The Manager enters requirements manually. The Backend rejects a payload whose total `Weight` is not 100. The LLM does not analyze requirements and does not generate skill drafts.

---

## 8. Recommended Indexes

- `IX_Users_Status` on `Users(Status)` — quickly filter `Active` accounts.
- `IX_PasswordResetTokens_UserId_ExpiresAt` on `PasswordResetTokens(UserId, ExpiresAt)` — find unexpired reset tokens by user.
- `IX_RefreshTokens_UserId_ExpiresAt` on `RefreshTokens(UserId, ExpiresAt)` — find refresh tokens by user.
- `IX_Employees_Status` on `Employees(Status)` — quickly filter `Active` employees.
- `IX_ProjectAssignments_Emp_Status_Dates` on `ProjectAssignments(EmployeeId, Status, StartDate, EndDate)` — optimize weekly workload queries.
- `IX_ProjectAssignments_Project_Status` on `ProjectAssignments(ProjectId, Status)` — list assignments by project.
- `IX_EmployeeAvailabilities_Emp_Dates` on `EmployeeAvailabilities(EmployeeId, StartDate, EndDate)` — quickly find leave that overlaps the project timeline.
- `IX_RecommendationRuns_Project_CreatedAt` on `RecommendationRuns(ProjectId, CreatedAt DESC)` — get the latest recommendation run for a project.
- `IX_EmployeeSkills_SkillId` on `EmployeeSkills(SkillId, ProficiencyLevel)` — speed up candidate filtering by mandatory skills.

---

## 9. EF Core (.NET 10) Mapping & Concurrency Conventions

- **Dates:** `DATE` columns (`StartDate`, `EndDate`) map to C# `DateOnly`; `DATETIME2` columns map to `DateTime` stored in **UTC** (`DateTime.UtcNow`).
- **Enums:** `Status`, `Priority`, `Decision`, and `Role` are C# `enum` values configured with `.HasConversion<string>()` and `HasMaxLength(30)`, plus a SQL Server Check Constraint that limits the valid value set.
- **Decimal precision:** Declare `HasPrecision(5, 2)`, `HasPrecision(4, 1)`, and `HasPrecision(10, 2)` explicitly in `IEntityTypeConfiguration<T>` to avoid EF Core truncation warnings.
- **Approve concurrency:** When the Manager confirms `Approve`, the Backend opens a SQL Server transaction (with a suitable isolation level or locks on the related `EmployeeId` list), recalculates weekly workload from current `Confirmed` assignments, then inserts new `ProjectAssignments`, so concurrent operations cannot exceed `EffectiveCapacity`.
