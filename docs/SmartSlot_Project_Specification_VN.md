# SMARTSLOT – AI-POWERED TEAM RESOURCE ALLOCATION SYSTEM

## 1. CONTEXT – BỐI CẢNH DỰ ÁN

SmartSlot là hệ thống hỗ trợ quản lý và phân bổ nguồn lực nhân sự cho các dự án (AI-Powered Team Resource Allocation System).

Hệ thống giúp Project Manager tìm kiếm và lựa chọn đội ngũ phù hợp dựa trên kỹ năng, kinh nghiệm, thời gian khả dụng và khối lượng công việc hiện tại của nhân viên.

SmartSlot kết hợp thuật toán tính điểm (Scoring Algorithm) với LLM để giải thích vì sao một đội ngũ được đề xuất và rủi ro workload. Manager nhập yêu cầu dự án thủ công. LLM không phân tích requirement, không chọn người, không tính điểm và không phê duyệt assignment.

**Nguyên tắc cốt lõi: Manager nhập yêu cầu – Backend tính toán – Hệ thống đề xuất – Manager quyết định. LLM chỉ giải thích.**

AI không thay thế quyết định của Manager. Manager vẫn có quyền phê duyệt, từ chối, điều chỉnh đội ngũ được đề xuất hoặc gán thủ công.

### Mục tiêu
- Xác thực người dùng bằng email và mật khẩu.
- Quản lý nhân viên, kỹ năng và kinh nghiệm.
- Quản lý dự án và yêu cầu nhân sự.
- Theo dõi workload và availability theo tuần.
- Nhập yêu cầu dự án thủ công theo role, skill, giờ và kinh nghiệm.
- Tự động đề xuất tổ hợp nhân sự phù hợp.
- Tính toán Matching Score và dùng LLM chỉ để giải thích kết quả Backend.
- Hỗ trợ Manager điều chỉnh và xác nhận Assignment.

## 2. PROBLEM – VẤN ĐỀ CẦN GIẢI QUYẾT

Trong môi trường có nhiều dự án hoạt động đồng thời, việc phân bổ nhân sự thường gặp các vấn đề:

1. Khó tìm kiếm nhân viên phù hợp với yêu cầu chuyên môn của từng dự án.
2. Việc lựa chọn nhân sự phụ thuộc nhiều vào đánh giá chủ quan.
3. Khó theo dõi workload khi nhân viên tham gia nhiều dự án cùng lúc.
4. Có nguy cơ phân công nhân viên vượt quá năng lực làm việc.
5. Khó tìm được tổ hợp đội ngũ phù hợp cho dự án có nhiều vị trí chuyên môn.
6. Thiếu cơ sở dữ liệu và công thức rõ ràng để giải thích quyết định phân công.
7. Khó đánh giá ảnh hưởng khi Manager muốn thay đổi thành viên trong đội.

## 3. SOLUTION – GIẢI PHÁP

SmartSlot cung cấp một nền tảng quản lý và hỗ trợ phân bổ nhân sự thông minh, gồm các module:

### 3.0. Authentication & Account
Hệ thống yêu cầu đăng nhập trước khi sử dụng các chức năng nghiệp vụ.

Người dùng đăng nhập bằng:
- Email
- Password

Quy tắc:
- Chỉ tài khoản `Users` mới được đăng nhập. `Employees` là hồ sơ nhân sự, không phải tài khoản hệ thống.
- Mật khẩu không lưu dạng plain text; Backend chỉ lưu `PasswordHash` (BCrypt).
- Tài khoản `Inactive` không được đăng nhập.
- Sau nhiều lần đăng nhập sai liên tiếp, tài khoản bị khóa tạm thời (`LockoutEndAt`).
- Hỗ trợ quên mật khẩu: gửi token đặt lại mật khẩu, token chỉ dùng một lần và có thời hạn.
- Hỗ trợ refresh token để duy trì phiên đăng nhập và logout để thu hồi phiên.
- Tài khoản demo mặc định dùng mật khẩu `test123` (lưu dưới dạng hash).

Tài khoản seed mặc định:
- Manager: `manager@smartslot.local` / `test123`
- Admin: `admin@smartslot.local` / `test123`

### 3.1. Employee Management
Quản lý thông tin nhân viên:
- Full Name, Email, Department, Job Title.
- Employment Status.
- Weekly Capacity Hours.
- Skills.
- Proficiency Level (1–5).
- Years of Experience.

### 3.2. Skill Management
Quản lý danh mục kỹ năng và cấp độ chuyên môn. Mỗi nhân viên có thể sở hữu nhiều kỹ năng với cấp độ và số năm kinh nghiệm tương ứng.

Ví dụ: C#, ASP.NET Core, SQL Server, React, Python, Business Analysis, Software Testing.

### 3.3. Project Management
Quản lý dự án:
- Project Name, Description.
- Start Date, End Date.
- Priority.
- Estimated Effort.
- Project Status.

### 3.4. Project Requirement Management
Mỗi dự án có thể yêu cầu nhiều vị trí nhân sự.

| Role | Headcount | Required Hours/Week |
|---|---:|---:|
| Project Manager | 1 | 10h |
| Business Analyst | 1 | 20h |
| Backend Engineer | 2 | 25h |
| Frontend Engineer | 1 | 25h |
| QA Engineer | 1 | 15h |

Mỗi vị trí có các yêu cầu về kỹ năng, cấp độ kỹ năng, kinh nghiệm tối thiểu và trọng số của từng kỹ năng.

### 3.5. Resource Availability & Workload
Hệ thống quản lý workload theo số giờ làm việc mỗi tuần.

Các chỉ số:
- Weekly Capacity: Tổng giờ làm việc tiêu chuẩn.
- Unavailable Hours: Số giờ không thể làm việc.
- Effective Capacity: Năng lực thực tế sau khi trừ thời gian không khả dụng.
- Committed Hours: Số giờ đã được phân bổ.
- Available Hours: Số giờ còn trống.
- Utilization: Tỷ lệ sử dụng năng lực.

Công thức:

EffectiveCapacity = WeeklyCapacity - UnavailableHours

AvailableHours = EffectiveCapacity - CommittedHours

Utilization = (CommittedHours / EffectiveCapacity) × 100

Ví dụ: Nhân viên có 40h/tuần, đã được phân công 25h thì còn 15h khả dụng, Utilization = 62.5%.

Quy tắc:
- Tính workload theo từng tuần, không sử dụng trung bình theo tháng.
- Phải kiểm tra toàn bộ thời gian dự án.
- Trừ giờ nghỉ phép hoặc thời gian không khả dụng.
- Chỉ Assignment đã xác nhận mới được tính vào Committed Hours.
- Không cho phép xác nhận Assignment vượt quá Effective Capacity.
- Manager tạo, sửa và xóa các khoảng Unavailable Hours của nhân viên.

### 3.6. Project Requirements
Manager nhập yêu cầu nhân sự thủ công theo dữ liệu có cấu trúc:
- Roles.
- Headcount.
- Required Skills.
- Skill Levels.
- Required Hours.
- Minimum Experience.
- Project Timeline.

LLM không phân tích mô tả dự án và không tạo requirement. Backend validate dữ liệu Manager nhập trước khi lưu.

### 3.7. Team Recommendation Engine
Đây là chức năng cốt lõi của SmartSlot.

Hệ thống thực hiện:
1. Lấy danh sách nhân viên Active.
2. Lấy yêu cầu nhân sự của dự án.
3. Lọc nhân viên theo kỹ năng, kinh nghiệm và availability.
4. Tính Individual Matching Score.
5. Tạo các tổ hợp nhân sự theo từng vị trí.
6. Kiểm tra workload và xung đột thời gian.
7. Tính Team Matching Score.
8. Xếp hạng và đề xuất Top 3 đội ngũ phù hợp nhất.

### 3.8. Assignment Management
Manager có thể:
- Approve Recommendation.
- Reject Recommendation.
- Manual Assign Employee.
- Replace Team Member.
- Simulate Team Changes.
- Xem sự thay đổi về điểm số và workload.

Mọi thay đổi đều phải được Backend kiểm tra và tính toán lại trước khi xác nhận.

## 4. MATCHING & SCORING ALGORITHM

Tất cả công thức tính điểm phải được triển khai trong C# Backend, có kết quả deterministic và có thể kiểm thử.

### 4.1. Individual Matching Score

IndividualScore = 0.4S + 0.3A + 0.2E + 0.1D

Trong đó:
- S: Skill Match Score.
- A: Availability Score.
- E: Experience Score.
- D: Deadline Fit Score.

Tất cả tiêu chí có thang điểm 0–100.

**Skill Match:**

S = Σ(wᵢ × sᵢ) / Σ(wᵢ)

sᵢ = min(100, EmployeeSkillLevel / RequiredSkillLevel × 100)

**Availability:**

A = min(100, AvailableHours / RequiredHours × 100)

Nhân viên phải đáp ứng đủ Required Hours trong tất cả các tuần của dự án. Nếu thiếu giờ ở bất kỳ tuần nào, không đủ điều kiện cho phương án phân công đó.

**Experience:**

E = min(100, EmployeeExperienceYears / RequiredExperienceYears × 100)

**Deadline Fit:**

Đánh giá khả năng đáp ứng thời gian dự án, lịch làm việc và không có xung đột thời gian. Các điều kiện bắt buộc phải được kiểm tra riêng, không chỉ bù trừ bằng điểm trung bình.

Các kỹ năng Mandatory và điều kiện bắt buộc không được phép bị bù bởi điểm cao ở tiêu chí khác.

### 4.2. Team Matching Score

Đối với đội hoàn chỉnh:

TeamScore = 0.8824M + 0.1176W

Trong đó:
- M: Average Individual Matching Score.
- W: Workload Balance Score.

M = Tổng Individual Scores / Tổng số thành viên.

W = 100 - min(100, StandardDeviation(UtilizationValues))

Workload Balance đánh giá mức độ phân bổ workload giữa các thành viên, không được ưu tiên hơn các điều kiện capacity bắt buộc.

Các đội chưa đủ Headcount phải được đánh dấu Partial Team và không xếp chung với đội hoàn chỉnh.

Trọng số phải được cấu hình tập trung, có thể điều chỉnh và lưu phiên bản thuật toán.

## 5. TEAM COMBINATION ALGORITHM

Sử dụng Candidate Filtering kết hợp Bounded Combination Search.

Quy trình:
1. Lọc ứng viên đủ điều kiện cho từng Role.
2. Tính và sắp xếp Individual Score.
3. Chọn tối đa 5–10 ứng viên tốt nhất cho mỗi Role.
4. Sinh các tổ hợp nhân sự theo đúng Headcount.
5. Đảm bảo không chọn trùng nhân viên trong cùng một Team, trừ khi cho phép kiêm nhiệm.
6. Kiểm tra Workload theo từng tuần.
7. Loại tổ hợp vi phạm Hard Constraints.
8. Tính Team Score.
9. Sắp xếp và trả về Top 3 Teams.

Đối với MVP, ưu tiên thuật toán đơn giản, dễ kiểm soát và phù hợp với quy mô dữ liệu demo.

## 6. DATABASE DESIGN

Sử dụng Microsoft SQL Server và Entity Framework Core Code First.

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

Thiết lập đầy đủ Foreign Keys, Unique Constraints, Check Constraints và Indexes.

Sử dụng Decimal cho giờ làm việc và điểm số. Không lưu AvailableHours hoặc Utilization cố định trong Employees vì đây là dữ liệu tính toán từ Assignment và Availability.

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
- JavaScript hoặc TypeScript.
- Axios.
- React Router.
- Recharts hoặc thư viện biểu đồ phù hợp.

**AI Integration**
- LLM API.
- Structured JSON Output.
- AI Assignment Explanation only.
- Không dùng LLM để phân tích requirement.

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

Tách biệt Controller, Service, DTO, Entity và Database Context. Không đặt toàn bộ Business Logic trong Controller.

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

Giao diện cần hiển thị rõ Team Score, Individual Score, Skill Match, Availability, Experience, Workload và lý do đề xuất.

## 8. AI INTEGRATION STRATEGY

LLM chỉ giải thích kết quả đã được Backend tính toán. LLM không phân tích requirement, không tính điểm, không chọn người và không quyết định Assignment.

Manager nhập Requirements thủ công. Backend chạy thuật toán matching. Chỉ có đúng một API LLM: giải thích recommendation.

### AI Assignment Explanation
Backend gửi kết quả tính toán cho LLM để giải thích:
- Tại sao Team được đề xuất.
- Điểm mạnh và điểm yếu của từng thành viên.
- Lý do xếp hạng.
- Rủi ro về Workload.
- Các yếu tố Manager cần cân nhắc.

Mọi con số trong phần giải thích phải dựa trên kết quả Backend cung cấp.

### AI Failure Handling
Nếu LLM API lỗi hoặc thiếu key, hệ thống vẫn phải hoạt động bình thường với nhập Requirements thủ công, tính điểm, tạo Recommendation bằng thuật toán và giải thích fallback từ số liệu Backend.

## 9. MANAGER DECISION WORKFLOW

Sau khi nhận Recommendation, Manager có thể:

**Approve:** Xác nhận đội ngũ và tạo Assignment chính thức.

**Modify:** Thay đổi thành viên, tính lại điểm và workload.

**Reject:** Từ chối đề xuất và lưu lý do.

**Manual Assignment:** Tự chọn nhân viên nhưng vẫn phải qua kiểm tra Hard Constraints.

Khi Approve:
- Sử dụng Database Transaction.
- Kiểm tra lại Workload tại thời điểm xác nhận.
- Ngăn ngừa việc phân công vượt Capacity do nhiều thao tác đồng thời.
- Lưu lịch sử quyết định.
- Không ghi đè Recommendation ban đầu khi Manager điều chỉnh.

## 10. API DESIGN

### Auth
- POST /api/auth/login
- POST /api/auth/refresh
- POST /api/auth/logout
- GET /api/auth/me
- POST /api/auth/forgot-password
- POST /api/auth/reset-password
- POST /api/auth/change-password

Các API nghiệp vụ yêu cầu JWT hợp lệ, trừ `login`, `refresh`, `forgot-password` và `reset-password`.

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

LLM chỉ giải thích recommendation. Không có API phân tích requirement.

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

Tất cả API cần có Validation, Exception Handling, HTTP Status Code phù hợp, Async/Await và Swagger Documentation.

## 11. PRODUCT VISION

SmartSlot không đơn thuần là hệ thống CRUD quản lý nhân viên và dự án.

Đây là Decision Support System giúp Manager phân bổ nguồn lực nhân sự dựa trên dữ liệu, thuật toán và AI.

Giá trị cốt lõi:

**Right People + Right Skills + Right Time + Balanced Workload = Better Project Teams**

Sản phẩm phải thể hiện rõ:
- Đội ngũ được đề xuất dựa trên dữ liệu nào.
- Công thức nào tạo ra điểm số.
- Tại sao đội ngũ đó phù hợp.
- Nhân viên còn bao nhiêu giờ khả dụng.
- Nếu thay đổi thành viên thì kết quả thay đổi như thế nào.
- Manager đưa ra quyết định cuối cùng ra sao.

Mục tiêu là xây dựng một MVP hoạt động thực tế, có thể kiểm thử và trình diễn được trong thời gian 10 ngày.
