# SmartSlot – API theo User Role

Tài liệu liệt kê API theo từng nhóm người dùng.

**Nguồn:** `SmartSlot_Project_Specification.md`  
**Auth:** JWT Bearer, trừ các API public được ghi rõ.  
**Header khi đã login:** `Authorization: Bearer {accessToken}`

## 1. Role trong hệ thống

| Role | Ai dùng | Mục đích |
|---|---|---|
| Public (chưa login) | Bất kỳ ai | Login, quên mật khẩu, health check |
| Manager | Project Manager | Quản lý dự án, yêu cầu nhân sự, recommendation, assignment |
| Admin | Quản trị hệ thống | Toàn bộ quyền Manager + quản trị dữ liệu nền (skill, employee, tài khoản user) |

`Employees` là hồ sơ nhân sự, không phải tài khoản đăng nhập.

Tài khoản demo:
- Manager: `manager@smartslot.local` / `test123`
- Admin: `admin@smartslot.local` / `test123`

**Kết luận kiểm tra mục 1:** đủ 3 nhóm người dùng. Không cần thêm role. `Employees` không login.

---

## 2. Public – chưa đăng nhập

Các API này không cần JWT.

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/health` | Kiểm tra API còn chạy | Gọi trực tiếp, không cần body |
| GET | `/api/health/database` | Kiểm tra kết nối SQL Server | Gọi trực tiếp, không cần body |
| POST | `/api/auth/login` | Đăng nhập bằng email + password | Body: `{ "email", "password" }` → nhận `accessToken`, `refreshToken`, thông tin user |
| POST | `/api/auth/refresh` | Lấy access token mới khi token cũ hết hạn | Body: `{ "refreshToken" }` |
| POST | `/api/auth/forgot-password` | Yêu cầu đặt lại mật khẩu | Body: `{ "email" }` → hệ thống tạo reset token (không trả password) |
| POST | `/api/auth/reset-password` | Đặt mật khẩu mới bằng reset token | Body: `{ "email", "token", "newPassword" }` |

**Kết luận kiểm tra mục 2:** đủ cho MVP. Không mở đăng ký public; tài khoản do Admin tạo. Không trả password hay `passwordHash`.

---

## 3. API dùng chung sau khi login (Manager và Admin)

Cần JWT. Dùng cho phiên đăng nhập của chính user hiện tại.

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/auth/me` | Xem thông tin tài khoản đang login | Không cần body; trả `id`, `fullName`, `email`, `role` |
| POST | `/api/auth/logout` | Đăng xuất, thu hồi refresh token | Body: `{ "refreshToken" }` |
| POST | `/api/auth/change-password` | Đổi mật khẩu khi đã login | Body: `{ "currentPassword", "newPassword" }` |

---

## 4. Manager

Manager dùng các API này để lập kế hoạch dự án, xem nguồn lực, nhận đề xuất đội ngũ và ra quyết định assignment.

**Trạng thái:** đã triển khai Project, Requirement, Availability CRUD, Recommendation, Assignment (kể cả manual) và API LLM giải thích recommendation. LLM không phân tích requirement.

### 4.1 Employee & Workload (xem / cập nhật phục vụ phân bổ)

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/employees` | Xem danh sách nhân viên | Query tùy chọn: `status`, `department`, `page`, `size` |
| GET | `/api/employees/{id}` | Xem chi tiết 1 nhân viên + skills | Truyền `id` trên URL |
| GET | `/api/employees/{id}/workload` | Xem workload theo tuần | Truyền `id`; có thể kèm `fromDate`, `toDate` |
| GET | `/api/employees/{id}/availability` | Xem lịch không khả dụng | Truyền `id` |
| POST | `/api/employees/{id}/availability` | Thêm khoảng không khả dụng | Body: `startDate`, `endDate`, `unavailableHoursPerWeek`, `reason` |
| PUT | `/api/availabilities/{id}` | Sửa khoảng không khả dụng | Truyền availability `id`; gửi lại toàn bộ field |
| DELETE | `/api/availabilities/{id}` | Xóa khoảng không khả dụng | Truyền availability `id` |
| POST | `/api/employees` | Thêm nhân viên | Body: thông tin nhân viên + weekly capacity |
| PUT | `/api/employees/{id}` | Cập nhật nhân viên | Body: các field cần sửa |
| DELETE | `/api/employees/{id}` | Ngưng dùng nhân viên | Ưu tiên chuyển `Inactive` nếu đã có assignment |

Các API employee ở mục 4.1 đã được làm cùng mục 5 vì Admin cũng dùng chung.

### 4.2 Skills (xem danh mục)

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/skills` | Lấy danh mục kỹ năng khi tạo requirement | Query tùy chọn: `category`, `page`, `size` |
| GET | `/api/skills/{id}` | Xem chi tiết 1 skill | Truyền `id` trên URL |

### 4.3 Projects

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/projects` | Xem danh sách dự án | Query tùy chọn: `status`, `priority`, `page`, `size` |
| POST | `/api/projects` | Tạo dự án mới | Body: name, dates, priority, estimated effort |
| GET | `/api/projects/{id}` | Xem chi tiết dự án | Truyền `id` |
| PUT | `/api/projects/{id}` | Cập nhật dự án | Body: các field cần sửa |
| DELETE | `/api/projects/{id}` | Hủy / xóa dự án | Ưu tiên `Cancelled` nếu đã có recommendation/assignment |

### 4.4 Requirements

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/projects/{id}/requirements` | Xem các vị trí cần tuyển của dự án | Truyền `project id` |
| POST | `/api/projects/{id}/requirements` | Thêm 1 vị trí + danh sách skill | Body gồm role, headcount, hours, skills; tổng `weight` = 100 |
| PUT | `/api/requirements/{id}` | Sửa requirement và bộ skill | Gửi lại toàn bộ danh sách skills |
| DELETE | `/api/requirements/{id}` | Xóa requirement chưa phát sinh assignment | Truyền `requirement id` |

### 4.5 AI hỗ trợ

**Trạng thái:** đã triển khai duy nhất API giải thích. LLM không phân tích requirement, không chọn người, không tính điểm, không approve assignment.

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| POST | `/api/projects/{id}/generate-ai-explanation` | Giải thích vì sao chọn team và rủi ro workload | Body: `{ "recommendationId" }`; số liệu lấy từ Backend |

LLM mặc định dùng Groq free tier: `https://api.groq.com/openai/v1`, model `openai/gpt-oss-120b`. Lấy key miễn phí tại [console.groq.com/keys](https://console.groq.com/keys), rồi đặt `Llm:ApiKey` hoặc biến môi trường `LLM_API_KEY` / `GROQ_API_KEY`. Nếu thiếu key hoặc LLM lỗi, API vẫn trả giải thích fallback từ số liệu Backend. Manager vẫn nhập requirement thủ công và chạy recommendation bằng thuật toán.

### 4.6 Recommendation

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| POST | `/api/projects/{id}/recommendations/generate` | Chạy thuật toán, đề xuất Top 3 team | Truyền `project id`; dự án phải có requirements |
| GET | `/api/projects/{id}/recommendations` | Xem các lần đề xuất của dự án | Truyền `project id` |
| GET | `/api/recommendations/{id}` | Xem chi tiết 1 team: điểm, thành viên, lý do | Truyền `recommendation id` |
| POST | `/api/recommendations/{id}/simulate` | Giả lập đổi thành viên, tính lại điểm/workload | Body: danh sách thành viên mới; chưa ghi assignment |

### 4.7 Assignment & quyết định Manager

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| POST | `/api/recommendations/{id}/approve` | Duyệt team, tạo assignment chính thức | Body tùy chọn: `{ "note" }`; Backend kiểm tra lại capacity |
| POST | `/api/recommendations/{id}/reject` | Từ chối đề xuất | Body: `{ "note" }` bắt buộc nên có lý do |
| POST | `/api/recommendations/{id}/adjust` | Đổi thành viên rồi lưu bản điều chỉnh | Body: thành viên mới; không ghi đè recommendation gốc |
| GET | `/api/projects/{id}/assignments` | Xem assignment hiện tại của dự án | Truyền `project id` |
| POST | `/api/projects/{id}/assignments/simulate` | Giả lập gán thủ công, tính lại điểm/workload | Body: `{ "members": [{ "employeeId", "projectRequirementId" }] }`; chưa ghi assignment |
| POST | `/api/projects/{id}/assignments/manual` | Xác nhận gán thủ công sau khi qua Hard Constraints | Body giống simulate; tạo assignment Confirmed, `teamRecommendationId = null` |

---

## 5. Admin

Admin dùng được toàn bộ API ở mục 3 và mục 4. Ngoài ra Admin chịu trách nhiệm dữ liệu nền, danh mục và tài khoản.

### 5.1 Skills (quản trị danh mục)

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/skills` | Xem danh mục kỹ năng | Giống Manager |
| GET | `/api/skills/{id}` | Xem chi tiết 1 skill | Truyền `id` |
| POST | `/api/skills` | Thêm skill mới | Body: `{ "name", "category", "description" }` |
| PUT | `/api/skills/{id}` | Sửa skill | Body: các field cần sửa |
| DELETE | `/api/skills/{id}` | Xóa skill chưa được dùng | Truyền `id`; nếu đang được employee/requirement dùng thì chặn xóa |

### 5.2 Employee master data

Admin dùng cùng nhóm Employee API như Manager (`GET/POST/PUT/DELETE /api/employees...`) để chuẩn hóa hồ sơ nhân sự trước khi Manager phân bổ.

Khi tạo/sửa employee, gửi kèm `skills`: `[{ "skillId", "proficiencyLevel", "yearsOfExperience" }]`.

### 5.3 User management (Admin)

Bổ sung vì mục 1 ghi Admin được khóa tài khoản, nhưng spec trước đó chưa có `/api/users`.

| Method | Endpoint | Usage | Cách dùng ngắn gọn |
|---|---|---|---|
| GET | `/api/users` | Xem danh sách tài khoản | Query tùy chọn: `role`, `status`, `page`, `size` |
| GET | `/api/users/{id}` | Xem chi tiết 1 tài khoản | Không trả `passwordHash` |
| POST | `/api/users` | Tạo tài khoản Manager/Admin | Body: `{ "fullName", "email", "password", "role" }` |
| PUT | `/api/users/{id}` | Sửa tên, role, khóa/mở tài khoản | Body: `{ "fullName", "role", "status" }`; `status = Inactive` để khóa |
| POST | `/api/users/{id}/reset-password` | Admin đặt lại mật khẩu hộ user | Body: `{ "newPassword" }` |

Quy tắc:
- Chỉ Admin gọi được `/api/users`.
- Không cho Admin tự khóa hoặc tự đổi role của chính mình.
- Không cho xóa/khóa Admin active cuối cùng.
- Khi khóa tài khoản hoặc reset mật khẩu, refresh token của user đó bị thu hồi.

### 5.4 Quyền Admin so với Manager

| Nhóm API | Manager | Admin |
|---|---|---|
| Auth public + phiên cá nhân | Có | Có |
| Xem employee, skill, project, workload | Có | Có |
| Tạo/sửa project, requirement, recommendation, assignment | Có | Có |
| Thêm/sửa/xóa skill | Không (chỉ xem) | Có |
| Thêm/sửa/xóa employee | Có (phục vụ phân bổ) | Có |
| Approve / Reject / Adjust recommendation | Có | Có |
| Quản trị user (`/api/users`) | Không | Có |

---

## 6. Luồng dùng nhanh

### Login
1. `POST /api/auth/login`
2. Lưu `accessToken` + `refreshToken`
3. Gọi API nghiệp vụ với header Bearer
4. Khi access token hết hạn: `POST /api/auth/refresh`
5. Kết thúc phiên: `POST /api/auth/logout`

### Manager phân bổ team
1. Tạo project → thêm requirements thủ công
2. `POST /api/projects/{id}/recommendations/generate`
3. Xem Top 3 → `POST /api/projects/{id}/generate-ai-explanation` nếu cần giải thích
4. `simulate` nếu muốn đổi người
5. `approve` / `adjust` / `reject`, hoặc gán thủ công bằng `assignments/simulate` rồi `assignments/manual`
6. `GET /api/projects/{id}/assignments` để xem kết quả

### Quên mật khẩu
1. `POST /api/auth/forgot-password`
2. User nhận token (email hoặc kênh demo)
3. `POST /api/auth/reset-password` với token + mật khẩu mới
4. Login lại bằng mật khẩu mới

### Admin chuẩn bị dữ liệu nền
1. Login Admin
2. Tạo skill → tạo employee + gán skill
3. Tạo thêm tài khoản Manager nếu cần
4. Khóa tài khoản bằng `PUT /api/users/{id}` với `status = Inactive`

---

## 7. Quy ước response

Thành công:

```json
{
  "success": true,
  "message": "…",
  "data": {}
}
```

Danh sách phân trang nằm trong `data`:

```json
{
  "page": 1,
  "size": 10,
  "total": 0,
  "totalPages": 0,
  "items": []
}
```

Lỗi thường gặp:
- `400` dữ liệu không hợp lệ
- `401` chưa login / token sai
- `403` đúng login nhưng sai role
- `404` không tìm thấy
- `409` xung đột nghiệp vụ (trùng email, vượt capacity, skill đang được dùng)
