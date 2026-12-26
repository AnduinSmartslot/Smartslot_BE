# SmartSlot – Database Design

**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core (Code First, .NET 10)

Tài liệu mô tả 15 bảng nghiệp vụ chính, các trường dữ liệu, quan hệ, ràng buộc, chiến lược xóa (Delete Behavior) và chỉ mục (Indexes) phục vụ cho hệ thống SmartSlot.

---

## 1. User, Employee & Skills Management

### 1.1 Users
Lưu tài khoản đăng nhập của Project Manager / Admin. `Employees` không dùng để login. Mật khẩu chỉ lưu `PasswordHash` (BCrypt), không lưu plain text. Tài khoản demo mặc định dùng mật khẩu `test123`.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | User ID |
| FullName | NVARCHAR(150) | NOT NULL | Họ và tên |
| Email | NVARCHAR(150) | NOT NULL | Email đăng nhập (UNIQUE) |
| PasswordHash | NVARCHAR(255) | NOT NULL | BCrypt hash của mật khẩu |
| Role | NVARCHAR(30) | NOT NULL | Manager / Admin |
| Status | NVARCHAR(30) | NOT NULL | Active / Inactive |
| FailedLoginCount | INT | NOT NULL | Số lần đăng nhập sai liên tiếp (mặc định `0`) |
| LockoutEndAt | DATETIME2 | NULL | Thời điểm hết khóa tạm thời (UTC) |
| LastLoginAt | DATETIME2 | NULL | Lần đăng nhập thành công gần nhất (UTC) |
| CreatedAt | DATETIME2 | NOT NULL | Ngày tạo (UTC) |
| UpdatedAt | DATETIME2 | NULL | Ngày cập nhật (UTC) |

**Seed mặc định:**
- `Id = 1`, `manager@smartslot.local`, Role `Manager`, password `test123`
- `Id = 2`, `admin@smartslot.local`, Role `Admin`, password `test123`

### 1.1.1 PasswordResetTokens
Lưu token đặt lại mật khẩu cho luồng Forgot Password. Chỉ lưu hash của token, không lưu token gốc.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Token ID |
| UserId | INT (FK) | NOT NULL | Tham chiếu `Users.Id` |
| TokenHash | NVARCHAR(255) | NOT NULL | Hash của reset token (UNIQUE) |
| ExpiresAt | DATETIME2 | NOT NULL | Thời điểm hết hạn (UTC) |
| UsedAt | DATETIME2 | NULL | Thời điểm đã sử dụng (UTC); `NULL` = chưa dùng |
| CreatedAt | DATETIME2 | NOT NULL | Thời điểm tạo (UTC) |

### 1.1.2 RefreshTokens
Lưu refresh token để duy trì phiên đăng nhập và hỗ trợ logout / thu hồi phiên. Chỉ lưu hash của token.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Token ID |
| UserId | INT (FK) | NOT NULL | Tham chiếu `Users.Id` |
| TokenHash | NVARCHAR(255) | NOT NULL | Hash của refresh token (UNIQUE) |
| ExpiresAt | DATETIME2 | NOT NULL | Thời điểm hết hạn (UTC) |
| RevokedAt | DATETIME2 | NULL | Thời điểm thu hồi (UTC); `NULL` = còn hiệu lực |
| CreatedAt | DATETIME2 | NOT NULL | Thời điểm tạo (UTC) |

**Relationships:**
- `Users` 1–N `PasswordResetTokens`
- `Users` 1–N `RefreshTokens`

### 1.2 Employees
Lưu thông tin nhân viên. Không lưu `AvailableHours` hay `Utilization` cố định vì đây là dữ liệu tính động theo tuần từ `ProjectAssignments` và `EmployeeAvailabilities`.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Employee ID |
| FullName | NVARCHAR(150) | NOT NULL | Họ và tên |
| Email | NVARCHAR(150) | NOT NULL | Email (UNIQUE) |
| Department | NVARCHAR(100) | NOT NULL | Phòng ban |
| JobTitle | NVARCHAR(100) | NOT NULL | Chức danh |
| WeeklyCapacityHours | DECIMAL(5,2) | NOT NULL | Số giờ làm việc tiêu chuẩn mỗi tuần (mặc định 40.00) |
| Status | NVARCHAR(30) | NOT NULL | Active / Inactive |
| CreatedAt | DATETIME2 | NOT NULL | Ngày tạo (UTC) |
| UpdatedAt | DATETIME2 | NULL | Ngày cập nhật (UTC) |

### 1.3 Skills
Danh sách kỹ năng dùng chung trong hệ thống.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Skill ID |
| Name | NVARCHAR(100) | NOT NULL | Tên kỹ năng (UNIQUE) |
| Category | NVARCHAR(100) | NOT NULL | Nhóm kỹ năng (Backend, Frontend, QA, BA, ...) |
| Description | NVARCHAR(500) | NULL | Mô tả |

### 1.4 EmployeeSkills
Bảng liên kết nhân viên với kỹ năng, đồng thời lưu trình độ và kinh nghiệm.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| EmployeeId | INT (FK) | NOT NULL | Tham chiếu `Employees.Id` |
| SkillId | INT (FK) | NOT NULL | Tham chiếu `Skills.Id` |
| ProficiencyLevel | INT | NOT NULL | Trình độ từ 1–5 |
| YearsOfExperience | DECIMAL(4,1) | NOT NULL | Số năm kinh nghiệm |

**Relationships:**
- `Employees` 1–N `EmployeeSkills`
- `Skills` 1–N `EmployeeSkills`
- `Employees` và `Skills` có quan hệ N–N thông qua `EmployeeSkills`

---

## 2. Project & Requirements Management

### 2.1 Projects
Lưu thông tin dự án cần phân bổ nhân sự.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Project ID |
| Name | NVARCHAR(200) | NOT NULL | Tên dự án |
| Description | NVARCHAR(MAX) | NULL | Mô tả dự án |
| StartDate | DATE | NOT NULL | Ngày bắt đầu |
| EndDate | DATE | NOT NULL | Ngày kết thúc |
| Priority | NVARCHAR(30) | NOT NULL | Low / Medium / High |
| Status | NVARCHAR(30) | NOT NULL | Draft / Planning / Active / Completed / Cancelled |
| EstimatedEffort | DECIMAL(10,2) | NULL | Tổng effort dự kiến (giờ) |
| CreatedAt | DATETIME2 | NOT NULL | Ngày tạo (UTC) |
| UpdatedAt | DATETIME2 | NULL | Ngày cập nhật (UTC) |

### 2.2 ProjectRequirements
Lưu các vị trí, số lượng nhân sự và thời gian cần thiết cho từng dự án.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Requirement ID |
| ProjectId | INT (FK) | NOT NULL | Tham chiếu `Projects.Id` |
| RoleName | NVARCHAR(100) | NOT NULL | Vị trí cần phân bổ |
| RequiredHeadcount | INT | NOT NULL | Số nhân sự cần |
| RequiredHoursPerWeek | DECIMAL(5,2) | NOT NULL | Số giờ mỗi tuần cho mỗi nhân sự |
| MinExperienceYears | DECIMAL(4,1) | NOT NULL | Kinh nghiệm tối thiểu |
| IsMandatory | BIT | NOT NULL | Vị trí bắt buộc (mặc định `1`) |

### 2.3 RequirementSkills
Lưu các kỹ năng yêu cầu cho từng vị trí trong dự án.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| ProjectRequirementId | INT (FK) | NOT NULL | Tham chiếu `ProjectRequirements.Id` |
| SkillId | INT (FK) | NOT NULL | Tham chiếu `Skills.Id` |
| RequiredLevel | INT | NOT NULL | Trình độ yêu cầu từ 1–5 |
| Weight | DECIMAL(5,2) | NOT NULL | Trọng số kỹ năng (%) |
| IsMandatory | BIT | NOT NULL | Kỹ năng bắt buộc |

**Relationships:**
- `Projects` 1–N `ProjectRequirements`
- `ProjectRequirements` 1–N `RequirementSkills`
- `Skills` 1–N `RequirementSkills`
- `ProjectRequirements` và `Skills` có quan hệ N–N thông qua `RequirementSkills`

---

## 3. Resource Availability & Workload

### 3.1 EmployeeAvailabilities
Lưu khoảng thời gian nhân viên không thể làm việc (nghỉ phép, đào tạo, lịch bận cố định...).

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| EmployeeId | INT (FK) | NOT NULL | Tham chiếu `Employees.Id` |
| StartDate | DATE | NOT NULL | Ngày bắt đầu |
| EndDate | DATE | NOT NULL | Ngày kết thúc |
| UnavailableHoursPerWeek | DECIMAL(5,2) | NOT NULL | Số giờ không khả dụng mỗi tuần |
| Reason | NVARCHAR(255) | NULL | Lý do |

### 3.2 ProjectAssignments
Lưu nhân viên được phân công vào dự án và số giờ làm việc đã cam kết.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Assignment ID |
| ProjectId | INT (FK) | NOT NULL | Tham chiếu `Projects.Id` |
| EmployeeId | INT (FK) | NOT NULL | Tham chiếu `Employees.Id` |
| ProjectRequirementId | INT (FK) | NOT NULL | Tham chiếu `ProjectRequirements.Id` |
| TeamRecommendationId | INT (FK) | NULL | Tham chiếu `TeamRecommendations.Id` (`NULL` nếu là Manual Assignment) |
| AllocatedHoursPerWeek | DECIMAL(5,2) | NOT NULL | Số giờ phân bổ mỗi tuần |
| StartDate | DATE | NOT NULL | Ngày bắt đầu |
| EndDate | DATE | NOT NULL | Ngày kết thúc |
| Status | NVARCHAR(30) | NOT NULL | Proposed / Confirmed / Cancelled |
| CreatedAt | DATETIME2 | NOT NULL | Ngày tạo (UTC) |
| UpdatedAt | DATETIME2 | NULL | Ngày cập nhật (UTC) |

**Relationships:**
- `Employees` 1–N `EmployeeAvailabilities`
- `Employees` 1–N `ProjectAssignments`
- `Projects` 1–N `ProjectAssignments`
- `ProjectRequirements` 1–N `ProjectAssignments`
- `TeamRecommendations` 1–N `ProjectAssignments` (optional)

**Workload rule:** Chỉ các assignment có trạng thái `Confirmed` mới được tính vào `CommittedHours`.

---

## 4. Recommendation Engine

### 4.1 RecommendationRuns
Lưu mỗi lần hệ thống chạy thuật toán đề xuất đội nhóm cho một dự án.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Run ID |
| ProjectId | INT (FK) | NOT NULL | Tham chiếu `Projects.Id` |
| AlgorithmVersion | NVARCHAR(50) | NOT NULL | Phiên bản thuật toán (vd: `v1.0.0`) |
| CreatedAt | DATETIME2 | NOT NULL | Thời điểm chạy (UTC) |
| Status | NVARCHAR(30) | NOT NULL | Completed / Failed |
| InputSnapshot | NVARCHAR(MAX) | NOT NULL | JSON snapshot yêu cầu dự án, cấu hình trọng số và tham số Top-K tại thời điểm chạy |

### 4.2 TeamRecommendations
Lưu các đội nhóm được đề xuất trong một lần chạy, bao gồm cả đội điều chỉnh bởi Manager (không ghi đè đề xuất gốc).

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Recommendation ID |
| RecommendationRunId | INT (FK) | NOT NULL | Tham chiếu `RecommendationRuns.Id` |
| ParentRecommendationId | INT (FK) | NULL | Tham chiếu `TeamRecommendations.Id` (chỉ có giá trị khi tạo từ thao tác `Adjust/Modify`) |
| Rank | INT | NOT NULL | Thứ hạng đội nhóm (1, 2, 3...) trong cùng nhóm Complete/Partial |
| IsPartialTeam | BIT | NOT NULL | `0` = Đội hoàn chỉnh đủ headcount; `1` = Partial Team (không xếp chung với đội hoàn chỉnh) |
| TotalScore | DECIMAL(5,2) | NOT NULL | Điểm tổng thể (`TeamScore`) |
| AverageIndividualScore | DECIMAL(5,2) | NOT NULL | Điểm trung bình cá nhân (`M`) |
| WorkloadBalanceScore | DECIMAL(5,2) | NOT NULL | Điểm cân bằng tải (`W`) |
| Explanation | NVARCHAR(MAX) | NULL | Giải thích đề xuất (Algorithmic / AI) |
| Status | NVARCHAR(30) | NOT NULL | Suggested / Approved / Rejected / Modified |
| CreatedAt | DATETIME2 | NOT NULL | Thời điểm tạo (UTC) |

### 4.3 RecommendationMembers
Lưu thành viên, số giờ dự kiến phân bổ và breakdown điểm đánh giá của từng người trong một đội nhóm được đề xuất.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | ID |
| TeamRecommendationId | INT (FK) | NOT NULL | Tham chiếu `TeamRecommendations.Id` |
| EmployeeId | INT (FK) | NOT NULL | Tham chiếu `Employees.Id` |
| ProjectRequirementId | INT (FK) | NOT NULL | Tham chiếu `ProjectRequirements.Id` |
| AllocatedHoursPerWeek | DECIMAL(5,2) | NOT NULL | Snapshot số giờ/tuần dự kiến phân bổ tại thời điểm đề xuất |
| PeakUtilization | DECIMAL(5,2) | NOT NULL | Tỷ lệ Utilization cao nhất (%) trong các tuần dự án nếu phân công |
| IndividualScore | DECIMAL(5,2) | NOT NULL | Điểm cá nhân (0–100) |
| SkillScore | DECIMAL(5,2) | NOT NULL | Điểm kỹ năng `S` (0–100) |
| AvailabilityScore | DECIMAL(5,2) | NOT NULL | Điểm khả dụng `A` (0–100) |
| ExperienceScore | DECIMAL(5,2) | NOT NULL | Điểm kinh nghiệm `E` (0–100) |
| DeadlineScore | DECIMAL(5,2) | NOT NULL | Điểm phù hợp tiến độ `D` (0–100) |

**Relationships:**
- `Projects` 1–N `RecommendationRuns`
- `RecommendationRuns` 1–N `TeamRecommendations`
- `TeamRecommendations` 1–N `TeamRecommendations` (self-referencing qua `ParentRecommendationId`)
- `TeamRecommendations` 1–N `RecommendationMembers`
- `Employees` 1–N `RecommendationMembers`
- `ProjectRequirements` 1–N `RecommendationMembers`

---

## 5. Manager Decision

### 5.1 AssignmentDecisions
Lưu lịch sử quyết định của Manager đối với từng đội nhóm được đề xuất.

| Column | Data type | Nullable | Description |
|---|---|---|---|
| Id | INT (PK, IDENTITY) | NOT NULL | Decision ID |
| TeamRecommendationId | INT (FK) | NOT NULL | Tham chiếu `TeamRecommendations.Id` |
| ManagerId | INT (FK) | NOT NULL | Tham chiếu `Users.Id` |
| Decision | NVARCHAR(30) | NOT NULL | Approved / Rejected / Modified |
| Note | NVARCHAR(MAX) | NULL | Lý do / Ghi chú của Manager |
| CreatedAt | DATETIME2 | NOT NULL | Thời điểm quyết định (UTC) |

**Relationships:**
- `TeamRecommendations` 1–N `AssignmentDecisions`
- `Users` 1–N `AssignmentDecisions`

`ManagerId` tham chiếu `Users.Id` của tài khoản đang đăng nhập.

---

## 6. Tổng hợp Relationship & Delete Behavior (SQL Server / EF Core)

Để tránh lỗi **`may cause cycles or multiple cascade paths`** trên Microsoft SQL Server và bảo toàn lịch sử audit, mọi FK phải cấu hình `DeleteBehavior` tường minh trong EF Core Fluent API:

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

**Lưu ý xóa dữ liệu:** Với `Employees`, `Projects`, `Users`, hệ thống ưu tiên chuyển trạng thái (`Inactive` / `Cancelled`) thay vì hard delete khi đã phát sinh Assignment hoặc Recommendation.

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
- `ProjectRequirements(ProjectId, RoleName)` — UNIQUE *(mỗi dự án không trùng tên vị trí)*
- `RecommendationMembers(TeamRecommendationId, EmployeeId)` — UNIQUE *(không cho phép 1 nhân viên xuất hiện nhiều lần trong cùng một TeamRecommendation khi chưa hỗ trợ kiêm nhiệm)*
- `TeamRecommendations(RecommendationRunId, IsPartialTeam, Rank)` — UNIQUE *(chỉ áp dụng cho bản ghi gốc `WHERE ParentRecommendationId IS NULL` bằng Filtered Unique Index)*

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
- Các cột điểm (`TotalScore`, `AverageIndividualScore`, `WorkloadBalanceScore`, `IndividualScore`, `SkillScore`, `AvailabilityScore`, `ExperienceScore`, `DeadlineScore`) nằm trong khoảng `0` đến `100`
- `RecommendationMembers.AllocatedHoursPerWeek > 0` và `PeakUtilization` nằm trong khoảng `0` đến `100`
- Các cột enum lưu dạng chuỗi phải thuộc tập giá trị hợp lệ:
  - `Users.Role` ∈ {`Manager`, `Admin`}
  - `Users.Status`, `Employees.Status` ∈ {`Active`, `Inactive`}
  - `Projects.Priority` ∈ {`Low`, `Medium`, `High`}
  - `Projects.Status` ∈ {`Draft`, `Planning`, `Active`, `Completed`, `Cancelled`}
  - `ProjectAssignments.Status` ∈ {`Proposed`, `Confirmed`, `Cancelled`}
  - `RecommendationRuns.Status` ∈ {`Completed`, `Failed`}
  - `TeamRecommendations.Status` ∈ {`Suggested`, `Approved`, `Rejected`, `Modified`}
  - `AssignmentDecisions.Decision` ∈ {`Approved`, `Rejected`, `Modified`}

### Application Layer Rules
- Không lưu mật khẩu hoặc token dạng plain text. Login so khớp `PasswordHash`; Forgot Password / Refresh Token chỉ lưu hash.
- Tài khoản `Users.Status = Inactive` hoặc đang trong thời gian `LockoutEndAt` không được đăng nhập.
- Reset token chỉ dùng một lần (`UsedAt`) và phải còn hạn (`ExpiresAt`).
- **Tổng `Weight` của `RequirementSkills` trong mỗi `ProjectRequirement` phải bằng đúng `100%`**:
  - API `POST /api/projects/{id}/requirements` và `PUT /api/requirements/{id}` nhận toàn bộ danh sách `Skills` trong một payload (thay thế đồng bộ theo batch) và validate `Sum(Weight) == 100`.
  - Manager nhập requirement thủ công. Backend từ chối payload nếu tổng `Weight` khác 100. LLM không phân tích requirement và không sinh draft skill.

---

## 8. Recommended Indexes

- `IX_Users_Status` trên `Users(Status)` — lọc nhanh tài khoản `Active`.
- `IX_PasswordResetTokens_UserId_ExpiresAt` trên `PasswordResetTokens(UserId, ExpiresAt)` — tìm token reset còn hạn theo user.
- `IX_RefreshTokens_UserId_ExpiresAt` trên `RefreshTokens(UserId, ExpiresAt)` — tìm refresh token theo user.
- `IX_Employees_Status` trên `Employees(Status)` — lọc nhanh danh sách nhân viên `Active`.
- `IX_ProjectAssignments_Emp_Status_Dates` trên `ProjectAssignments(EmployeeId, Status, StartDate, EndDate)` — tối ưu truy vấn tính workload theo tuần.
- `IX_ProjectAssignments_Project_Status` trên `ProjectAssignments(ProjectId, Status)` — xem danh sách assignment theo dự án.
- `IX_EmployeeAvailabilities_Emp_Dates` trên `EmployeeAvailabilities(EmployeeId, StartDate, EndDate)` — lọc nhanh lịch nghỉ phép trùng timeline dự án.
- `IX_RecommendationRuns_Project_CreatedAt` trên `RecommendationRuns(ProjectId, CreatedAt DESC)` — lấy lần chạy đề xuất mới nhất của dự án.
- `IX_EmployeeSkills_SkillId` trên `EmployeeSkills(SkillId, ProficiencyLevel)` — tăng tốc bước lọc ứng viên theo kỹ năng bắt buộc.

---

## 9. EF Core (.NET 10) Mapping & Concurrency Conventions

- **Ngày tháng:** Các cột `DATE` (`StartDate`, `EndDate`) map sang `DateOnly` trong C#; các cột `DATETIME2` map sang `DateTime` lưu theo **UTC** (`DateTime.UtcNow`).
- **Enum:** Các cột `Status`, `Priority`, `Decision`, `Role` định nghĩa bằng C# `enum` và cấu hình `.HasConversion<string>()` với độ dài `HasMaxLength(30)`, đồng thời có Check Constraint giới hạn tập giá trị hợp lệ ở SQL Server.
- **Decimal precision:** Khai báo tường minh `HasPrecision(5, 2)`, `HasPrecision(4, 1)`, `HasPrecision(10, 2)` trong `IEntityTypeConfiguration<T>` để tránh cảnh báo truncation của EF Core.
- **Approve Concurrency:** Khi Manager xác nhận `Approve`, Backend mở SQL Server Transaction (sử dụng isolation level phù hợp hoặc khóa theo danh sách `EmployeeId` liên quan), tính lại workload theo từng tuần từ các assignment `Confirmed` hiện hành trước khi insert `ProjectAssignments` mới nhằm chặn tuyệt đối tình trạng vượt `EffectiveCapacity` khi nhiều thao tác diễn ra đồng thời.
