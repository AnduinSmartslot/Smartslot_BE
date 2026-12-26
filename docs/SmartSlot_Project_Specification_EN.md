# SMARTSLOT – AI-POWERED TEAM RESOURCE ALLOCATION SYSTEM

English version of `SmartSlot_Project_Specification.md`.

## 1. CONTEXT

SmartSlot is a system that helps manage and allocate human resources to projects (AI-Powered Team Resource Allocation System).

The system helps a Project Manager find and choose a suitable team based on skills, experience, availability, and current workload.

SmartSlot combines a scoring algorithm with an LLM that only explains why a team was suggested and the workload risk. The Manager enters project requirements manually. The LLM does not analyze requirements, choose people, calculate scores, or approve assignments.

**Core principle: The Manager enters requirements – Backend calculates – The system suggests – The Manager decides. The LLM only explains.**

AI does not replace the Manager's decision. The Manager can still approve, reject, adjust the suggested team, or assign people manually.

### Goals
- Authenticate users with email and password.
- Manage employees, skills, and experience.
- Manage projects and staffing requirements.
- Track weekly workload and availability.
- Enter project requirements manually by role, skill, hours, and experience.
- Automatically suggest suitable staffing combinations.
- Calculate the Matching Score and use the LLM only to explain Backend results.
- Support the Manager in adjusting and confirming Assignments.

## 2. PROBLEM

In an environment with many concurrent projects, staffing usually has these problems:

1. It is hard to find employees who match each project's professional requirements.
2. Staff selection depends heavily on subjective judgment.
3. Workload is hard to track when employees join several projects at once.
4. There is a risk of assigning employees beyond their working capacity.
5. It is hard to find a suitable team combination for a project with several specialist roles.
6. There is no clear data and formula to explain assignment decisions.
7. It is hard to evaluate the impact when the Manager wants to change team members.

## 3. SOLUTION

SmartSlot provides a platform for management and intelligent staffing support, with these modules:

### 3.0. Authentication & Account
The system requires login before business features can be used.

Users sign in with:
- Email
- Password

Rules:
- Only `Users` accounts can log in. `Employees` are HR records, not system accounts.
- Passwords are not stored as plain text; the Backend stores only `PasswordHash` (BCrypt).
- `Inactive` accounts cannot log in.
- After several consecutive failed logins, the account is locked temporarily (`LockoutEndAt`).
- Forgot password is supported: a reset token is issued, can be used only once, and expires.
- Refresh tokens keep the login session, and logout revokes the session.
- Default demo accounts use password `test123` (stored as a hash).

Default seed accounts:
- Manager: `manager@smartslot.local` / `test123`
- Admin: `admin@smartslot.local` / `test123`

### 3.1. Employee Management
Manage employee information:
- Full Name, Email, Department, Job Title.
- Employment Status.
- Weekly Capacity Hours.
- Skills.
- Proficiency Level (1–5).
- Years of Experience.

### 3.2. Skill Management
Manage the skill catalog and proficiency levels. Each employee can have many skills, each with a level and years of experience.

Examples: C#, ASP.NET Core, SQL Server, React, Python, Business Analysis, Software Testing.

### 3.3. Project Management
Manage projects:
- Project Name, Description.
- Start Date, End Date.
- Priority.
- Estimated Effort.
- Project Status.

### 3.4. Project Requirement Management
Each project can require several staffing roles.

| Role | Headcount | Required Hours/Week |
|---|---:|---:|
| Project Manager | 1 | 10h |
| Business Analyst | 1 | 20h |
| Backend Engineer | 2 | 25h |
| Frontend Engineer | 1 | 25h |
| QA Engineer | 1 | 15h |

Each role has requirements for skills, skill level, minimum experience, and the weight of each skill.

### 3.5. Resource Availability & Workload
The system manages workload by weekly working hours.

Metrics:
- Weekly Capacity: standard total working hours.
- Unavailable Hours: hours the employee cannot work.
- Effective Capacity: actual capacity after subtracting unavailable time.
- Committed Hours: hours already allocated.
- Available Hours: remaining free hours.
- Utilization: capacity usage ratio.

Formulas:

EffectiveCapacity = WeeklyCapacity - UnavailableHours

AvailableHours = EffectiveCapacity - CommittedHours

Utilization = (CommittedHours / EffectiveCapacity) × 100

Example: An employee has 40h/week and is already assigned 25h, so 15h remain available and Utilization = 62.5%.

Rules:
- Calculate workload week by week, not as a monthly average.
- Check the full project duration.
- Subtract leave or unavailable time.
- Only confirmed Assignments count toward Committed Hours.
- Do not allow confirmation of an Assignment that exceeds Effective Capacity.
- The Manager can create, update, and delete employee Unavailable Hours periods.

### 3.6. Project Requirements
The Manager enters staffing requirements manually as structured data:
- Roles.
- Headcount.
- Required Skills.
- Skill Levels.
- Required Hours.
- Minimum Experience.
- Project Timeline.

The LLM does not analyze a project description and does not create requirements. The Backend validates the Manager's input before saving.

### 3.7. Team Recommendation Engine
This is SmartSlot's core feature.

The system:
1. Loads Active employees.
2. Loads the project's staffing requirements.
3. Filters employees by skills, experience, and availability.
4. Calculates Individual Matching Score.
5. Builds staffing combinations for each role.
6. Checks workload and schedule conflicts.
7. Calculates Team Matching Score.
8. Ranks and suggests the Top 3 most suitable teams.

### 3.8. Assignment Management
The Manager can:
- Approve Recommendation.
- Reject Recommendation.
- Manual Assign Employee.
- Replace Team Member.
- Simulate Team Changes.
- See how scores and workload change.

Every change must be validated and recalculated by the Backend before confirmation.

## 4. MATCHING & SCORING ALGORITHM

All scoring formulas must be implemented in the C# Backend, produce deterministic results, and be testable.

### 4.1. Individual Matching Score

IndividualScore = 0.4S + 0.3A + 0.2E + 0.1D

Where:
- S: Skill Match Score.
- A: Availability Score.
- E: Experience Score.
- D: Deadline Fit Score.

All criteria use a 0–100 scale.

**Skill Match:**

S = Σ(wᵢ × sᵢ) / Σ(wᵢ)

sᵢ = min(100, EmployeeSkillLevel / RequiredSkillLevel × 100)

**Availability:**

A = min(100, AvailableHours / RequiredHours × 100)

The employee must meet Required Hours in every week of the project. If any week is short of hours, the employee is not eligible for that assignment option.

**Experience:**

E = min(100, EmployeeExperienceYears / RequiredExperienceYears × 100)

**Deadline Fit:**

Evaluate the ability to meet the project timeline, work schedule, and absence of time conflicts. Mandatory conditions must be checked separately and cannot be offset by an average score.

Mandatory skills and hard constraints cannot be compensated by a high score on another criterion.

### 4.2. Team Matching Score

For a complete team:

TeamScore = 0.8824M + 0.1176W

Where:
- M: Average Individual Matching Score.
- W: Workload Balance Score.

M = Sum of Individual Scores / Number of members.

W = 100 - min(100, StandardDeviation(UtilizationValues))

Workload Balance evaluates how evenly workload is distributed among members. It must not outweigh mandatory capacity constraints.

Teams that do not meet Headcount must be marked Partial Team and must not be ranked together with complete teams.

Weights must be configured centrally, remain adjustable, and store the algorithm version.

## 5. TEAM COMBINATION ALGORITHM

Use Candidate Filtering combined with Bounded Combination Search.

Process:
1. Filter eligible candidates for each Role.
2. Calculate and sort Individual Score.
3. Keep at most 5–10 best candidates for each Role.
4. Generate staffing combinations that match Headcount.
5. Ensure the same employee is not selected twice in one Team, unless multi-role assignment is allowed.
6. Check Workload week by week.
7. Discard combinations that violate Hard Constraints.
8. Calculate Team Score.
9. Sort and return the Top 3 Teams.

For the MVP, prefer a simple algorithm that is easy to control and fits the demo data size.

## 6. DATABASE DESIGN

Use Microsoft SQL Server and Entity Framework Core Code First.

### Authentication

**Users**
- Id, FullName, Email, PasswordHash, Role, Status, FailedLoginCount, LockoutEndAt, LastLoginAt, CreatedAt, UpdatedAt.

**PasswordResetTokens**
- Id, UserId, TokenHash, ExpiresAt, UsedAt, CreatedAt.

**RefreshTokens**
- Id, UserId, TokenHash, ExpiresAt, RevokedAt, CreatedAt.

### Employee & Skills

**Employees**
- Id, FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status.

**Skills**
- Id, Name, Category, Description.

**EmployeeSkills**
- Id, EmployeeId, SkillId, ProficiencyLevel, YearsOfExperience.

### Project & Requirements

**Projects**
- Id, Name, Description, StartDate, EndDate, Priority, Status.

**ProjectRequirements**
- Id, ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory.

**RequirementSkills**
- Id, ProjectRequirementId, SkillId, RequiredLevel, Weight, IsMandatory.

### Availability & Assignment

**EmployeeAvailabilities**
- Id, EmployeeId, StartDate, EndDate, UnavailableHoursPerWeek, Reason.

**ProjectAssignments**
- Id, ProjectId, EmployeeId, ProjectRequirementId, AllocatedHoursPerWeek, StartDate, EndDate, Status.

### Recommendation & Decision

**RecommendationRuns**
- Id, ProjectId, AlgorithmVersion, CreatedAt, Status, InputSnapshot.

**TeamRecommendations**
- Id, RecommendationRunId, Rank, TotalScore, Explanation, Status.

**RecommendationMembers**
- Id, TeamRecommendationId, EmployeeId, ProjectRequirementId, IndividualScore, SkillScore, AvailabilityScore, ExperienceScore, DeadlineScore.

**AssignmentDecisions**
- Id, TeamRecommendationId, ManagerId, Decision, Note, CreatedAt.

Define Foreign Keys, Unique Constraints, Check Constraints, and Indexes in full.

Use Decimal for working hours and scores. Do not store AvailableHours or Utilization as fixed values on Employees, because those values are calculated from Assignment and Availability.

## 7. TECHNICAL ARCHITECTURE

### Technology Stack

**Backend**
- C#.
- ASP.NET Core Web API.
- Entity Framework Core.
- RESTful API.
- Dependency Injection.
- JWT Authentication.
- BCrypt password hashing.
- Swagger / OpenAPI.

**Database**
- Microsoft SQL Server.

**Frontend**
- React + Vite.
- JavaScript or TypeScript.
- Axios.
- React Router.
- Recharts or another suitable chart library.

**AI Integration**
- LLM API.
- Structured JSON Output.
- AI Assignment Explanation only.
- The LLM is not used to analyze requirements.

### Backend Modules

- AuthService.
- EmployeeService.
- SkillService.
- ProjectService.
- RequirementService.
- AvailabilityService.
- CandidateFilteringService.
- MatchingScoreService.
- TeamOptimizationService.
- TeamRecommendationService.
- AssignmentService.
- AIAssignmentExplanationService.

Keep Controller, Service, DTO, Entity, and Database Context separate. Do not put all business logic in the Controller.

### Frontend Pages

1. Login.
2. Forgot Password.
3. Reset Password.
4. Dashboard.
5. Employee Management.
6. Skill Management.
7. Project Management.
8. Project Requirements.
9. Resource Availability.
10. Team Recommendations.
11. Recommendation Detail.
12. Assignment Review.

The UI must clearly show Team Score, Individual Score, Skill Match, Availability, Experience, Workload, and the reason for the suggestion.

## 8. AI INTEGRATION STRATEGY

The LLM only explains results already calculated by the Backend. It does not analyze requirements, calculate scores, choose people, or decide Assignments.

The Manager enters Requirements manually. The Backend runs the matching algorithm. There is exactly one LLM API: recommendation explanation.

### AI Assignment Explanation
The Backend sends calculation results to the LLM to explain:
- Why the Team was suggested.
- Strengths and weaknesses of each member.
- Ranking reason.
- Workload risk.
- Factors the Manager should consider.

Every number in the explanation must come from Backend results.

### AI Failure Handling
If the LLM API fails or the key is missing, the system must still work with manual Requirements entry, scoring, Recommendation generation by the algorithm, and a fallback explanation from Backend facts.

## 9. MANAGER DECISION WORKFLOW

After receiving a Recommendation, the Manager can:

**Approve:** Confirm the team and create official Assignments.

**Modify:** Change members, then recalculate scores and workload.

**Reject:** Reject the suggestion and store the reason.

**Manual Assignment:** Choose employees manually, still subject to Hard Constraint checks.

On Approve:
- Use a Database Transaction.
- Recheck Workload at confirmation time.
- Prevent over-capacity assignment caused by concurrent operations.
- Store decision history.
- Do not overwrite the original Recommendation when the Manager adjusts the team.

## 10. API DESIGN

### Auth
- POST /api/auth/login
- POST /api/auth/refresh
- POST /api/auth/logout
- GET /api/auth/me
- POST /api/auth/forgot-password
- POST /api/auth/reset-password
- POST /api/auth/change-password

Business APIs require a valid JWT, except `login`, `refresh`, `forgot-password`, and `reset-password`.

### Employee
- GET /api/employees
- POST /api/employees
- GET /api/employees/{id}
- PUT /api/employees/{id}
- DELETE /api/employees/{id}
- GET /api/employees/{id}/workload
- GET /api/employees/{id}/availability
- POST /api/employees/{id}/availability
- PUT /api/availabilities/{id}
- DELETE /api/availabilities/{id}

### Skills
- GET /api/skills
- GET /api/skills/{id}
- POST /api/skills
- PUT /api/skills/{id}
- DELETE /api/skills/{id}

### Users (Admin)
- GET /api/users
- GET /api/users/{id}
- POST /api/users
- PUT /api/users/{id}
- POST /api/users/{id}/reset-password

### Projects
- GET /api/projects
- POST /api/projects
- GET /api/projects/{id}
- PUT /api/projects/{id}
- DELETE /api/projects/{id}

### Requirements
- GET /api/projects/{id}/requirements
- POST /api/projects/{id}/requirements
- PUT /api/requirements/{id}
- DELETE /api/requirements/{id}

### AI
- POST /api/projects/{id}/generate-ai-explanation

The LLM only explains recommendations. There is no requirement-analysis API.

### Recommendation
- POST /api/projects/{id}/recommendations/generate
- GET /api/projects/{id}/recommendations
- GET /api/recommendations/{id}
- POST /api/recommendations/{id}/simulate

### Assignment
- POST /api/recommendations/{id}/approve
- POST /api/recommendations/{id}/reject
- POST /api/recommendations/{id}/adjust
- GET /api/projects/{id}/assignments
- POST /api/projects/{id}/assignments/simulate
- POST /api/projects/{id}/assignments/manual

All APIs need Validation, Exception Handling, appropriate HTTP Status Codes, Async/Await, and Swagger Documentation.

## 11. PRODUCT VISION

SmartSlot is not only a CRUD system for employees and projects.

It is a Decision Support System that helps the Manager allocate human resources based on data, algorithms, and AI.

Core value:

**Right People + Right Skills + Right Time + Balanced Workload = Better Project Teams**

The product must clearly show:
- Which data the suggested team is based on.
- Which formula produced the score.
- Why that team fits.
- How many available hours each employee still has.
- How the result changes if members change.
- How the Manager makes the final decision.

The goal is a working MVP that can be tested and demonstrated within 10 days.
