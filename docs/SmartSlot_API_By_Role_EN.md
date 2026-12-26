# SmartSlot – APIs by User Role

English version of `SmartSlot_API_By_Role_VN.md`.

This document lists APIs by user group.

**Source:** `SmartSlot_Project_Specification.md`  
**Auth:** JWT Bearer, except the public APIs listed below.  
**Header after login:** `Authorization: Bearer {accessToken}`

## 1. Roles in the system

| Role | Who uses it | Purpose |
|---|---|---|
| Public (not logged in) | Anyone | Login, forgot password, health check |
| Manager | Project Manager | Manage projects, staffing requirements, recommendations, assignments |
| Admin | System administrator | All Manager permissions + master data (skills, employees, user accounts) |

`Employees` are HR records, not login accounts.

Demo accounts:
- Manager: `manager@smartslot.local` / `test123`
- Admin: `admin@smartslot.local` / `test123`

**Section 1 review:** the 3 user groups are sufficient. No extra role is needed. `Employees` do not log in.

---

## 2. Public – not logged in

These APIs do not require a JWT.

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/health` | Check that the API is running | Call directly, no body |
| GET | `/api/health/database` | Check the SQL Server connection | Call directly, no body |
| POST | `/api/auth/login` | Sign in with email + password | Body: `{ "email", "password" }` → returns `accessToken`, `refreshToken`, user info |
| POST | `/api/auth/refresh` | Get a new access token when the old one expires | Body: `{ "refreshToken" }` |
| POST | `/api/auth/forgot-password` | Request a password reset | Body: `{ "email" }` → the system creates a reset token (does not return the password) |
| POST | `/api/auth/reset-password` | Set a new password with a reset token | Body: `{ "email", "token", "newPassword" }` |

**Section 2 review:** sufficient for the MVP. Public registration is not open; Admin creates accounts. Password and `passwordHash` are never returned.

---

## 3. Shared APIs after login (Manager and Admin)

JWT is required. Used for the current user's own session.

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/auth/me` | View the signed-in account | No body; returns `id`, `fullName`, `email`, `role` |
| POST | `/api/auth/logout` | Sign out and revoke the refresh token | Body: `{ "refreshToken" }` |
| POST | `/api/auth/change-password` | Change password while logged in | Body: `{ "currentPassword", "newPassword" }` |

---

## 4. Manager

Managers use these APIs to plan projects, review resources, receive team suggestions, and make assignment decisions.

**Status:** Project, Requirement, Availability CRUD, Recommendation, Assignment (including manual), and the LLM recommendation-explanation API are implemented. The LLM does not analyze requirements.

### 4.1 Employee & Workload (view / update for allocation)

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/employees` | View the employee list | Optional query: `status`, `department`, `page`, `size` |
| GET | `/api/employees/{id}` | View one employee + skills | Pass `id` in the URL |
| GET | `/api/employees/{id}/workload` | View weekly workload | Pass `id`; optional `fromDate`, `toDate` |
| GET | `/api/employees/{id}/availability` | View unavailable periods | Pass `id` |
| POST | `/api/employees/{id}/availability` | Add an unavailable period | Body: `startDate`, `endDate`, `unavailableHoursPerWeek`, `reason` |
| PUT | `/api/availabilities/{id}` | Update an unavailable period | Pass availability `id`; send the full field set |
| DELETE | `/api/availabilities/{id}` | Delete an unavailable period | Pass availability `id` |
| POST | `/api/employees` | Add an employee | Body: employee info + weekly capacity |
| PUT | `/api/employees/{id}` | Update an employee | Body: fields to change |
| DELETE | `/api/employees/{id}` | Stop using an employee | Prefer `Inactive` if assignments already exist |

The employee APIs in 4.1 were implemented together with section 5 because Admin also uses them.

### 4.2 Skills (view catalog)

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/skills` | Load the skill catalog when creating a requirement | Optional query: `category`, `page`, `size` |
| GET | `/api/skills/{id}` | View one skill | Pass `id` in the URL |

### 4.3 Projects

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/projects` | View the project list | Optional query: `status`, `priority`, `page`, `size` |
| POST | `/api/projects` | Create a project | Body: name, dates, priority, estimated effort |
| GET | `/api/projects/{id}` | View project detail | Pass `id` |
| PUT | `/api/projects/{id}` | Update a project | Body: fields to change |
| DELETE | `/api/projects/{id}` | Cancel / delete a project | Prefer `Cancelled` if recommendations or assignments already exist |

### 4.4 Requirements

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/projects/{id}/requirements` | View roles needed by the project | Pass `project id` |
| POST | `/api/projects/{id}/requirements` | Add one role + skill list | Body includes role, headcount, hours, skills; total `weight` = 100 |
| PUT | `/api/requirements/{id}` | Edit a requirement and its skills | Send the full skills list again |
| DELETE | `/api/requirements/{id}` | Delete a requirement that has no assignment yet | Pass `requirement id` |

### 4.5 AI support

**Status:** only the explanation API is implemented. The LLM does not analyze requirements, choose people, calculate scores, or approve assignments.

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| POST | `/api/projects/{id}/generate-ai-explanation` | Explain why a team was chosen and workload risk | Body: `{ "recommendationId" }`; numbers come from the Backend |

The default LLM is Groq free tier: `https://api.groq.com/openai/v1`, model `openai/gpt-oss-120b`. Get a free key at [console.groq.com/keys](https://console.groq.com/keys), then set `Llm:ApiKey` or the environment variable `LLM_API_KEY` / `GROQ_API_KEY`. If the key is missing or the LLM fails, the API still returns a fallback explanation from Backend facts. The Manager still enters requirements manually and runs recommendation with the algorithm.

### 4.6 Recommendation

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| POST | `/api/projects/{id}/recommendations/generate` | Run the algorithm and suggest the Top 3 teams | Pass `project id`; the project must have requirements |
| GET | `/api/projects/{id}/recommendations` | View recommendation runs for the project | Pass `project id` |
| GET | `/api/recommendations/{id}` | View one team: scores, members, reasons | Pass `recommendation id` |
| POST | `/api/recommendations/{id}/simulate` | Simulate a member change and recalculate score/workload | Body: new member list; does not write assignments |

### 4.7 Assignment & Manager decision

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| POST | `/api/recommendations/{id}/approve` | Approve the team and create official assignments | Optional body: `{ "note" }`; Backend rechecks capacity |
| POST | `/api/recommendations/{id}/reject` | Reject a suggestion | Body: `{ "note" }` should include a reason |
| POST | `/api/recommendations/{id}/adjust` | Change members and save an adjusted copy | Body: new members; does not overwrite the original recommendation |
| GET | `/api/projects/{id}/assignments` | View current project assignments | Pass `project id` |
| POST | `/api/projects/{id}/assignments/simulate` | Simulate a manual team and recalculate score/workload | Body: `{ "members": [{ "employeeId", "projectRequirementId" }] }`; does not write assignments |
| POST | `/api/projects/{id}/assignments/manual` | Confirm a manual team after Hard Constraint checks | Same body as simulate; creates Confirmed assignments with `teamRecommendationId = null` |

---

## 5. Admin

Admin can use every API in sections 3 and 4. Admin is also responsible for master data, catalogs, and accounts.

### 5.1 Skills (catalog administration)

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/skills` | View the skill catalog | Same as Manager |
| GET | `/api/skills/{id}` | View one skill | Pass `id` |
| POST | `/api/skills` | Add a skill | Body: `{ "name", "category", "description" }` |
| PUT | `/api/skills/{id}` | Edit a skill | Body: fields to change |
| DELETE | `/api/skills/{id}` | Delete an unused skill | Pass `id`; delete is blocked if an employee or requirement still uses it |

### 5.2 Employee master data

Admin uses the same Employee APIs as Manager (`GET/POST/PUT/DELETE /api/employees...`) to standardize HR records before Manager allocation.

When creating or updating an employee, send `skills`: `[{ "skillId", "proficiencyLevel", "yearsOfExperience" }]`.

### 5.3 User management (Admin)

Added because section 1 says Admin can lock accounts, but the earlier spec did not include `/api/users`.

| Method | Endpoint | Usage | Short how-to |
|---|---|---|---|
| GET | `/api/users` | View the account list | Optional query: `role`, `status`, `page`, `size` |
| GET | `/api/users/{id}` | View one account | Does not return `passwordHash` |
| POST | `/api/users` | Create a Manager/Admin account | Body: `{ "fullName", "email", "password", "role" }` |
| PUT | `/api/users/{id}` | Edit name, role, lock/unlock | Body: `{ "fullName", "role", "status" }`; `status = Inactive` locks the account |
| POST | `/api/users/{id}/reset-password` | Admin resets a user's password | Body: `{ "newPassword" }` |

Rules:
- Only Admin can call `/api/users`.
- Admin cannot lock or change the role of their own account.
- The last active Admin cannot be deleted or locked.
- Locking an account or resetting a password revokes that user's refresh tokens.

### 5.4 Admin permissions compared with Manager

| API group | Manager | Admin |
|---|---|---|
| Public auth + personal session | Yes | Yes |
| View employees, skills, projects, workload | Yes | Yes |
| Create/edit projects, requirements, recommendations, assignments | Yes | Yes |
| Add/edit/delete skills | No (view only) | Yes |
| Add/edit/delete employees | Yes (for allocation) | Yes |
| Approve / Reject / Adjust recommendation | Yes | Yes |
| User administration (`/api/users`) | No | Yes |

---

## 6. Quick flows

### Login
1. `POST /api/auth/login`
2. Store `accessToken` + `refreshToken`
3. Call business APIs with the Bearer header
4. When the access token expires: `POST /api/auth/refresh`
5. End the session: `POST /api/auth/logout`

### Manager team allocation
1. Create a project → add requirements manually
2. `POST /api/projects/{id}/recommendations/generate`
3. Review Top 3 → `POST /api/projects/{id}/generate-ai-explanation` if an explanation is needed
4. `simulate` if members should change
5. `approve` / `adjust` / `reject`, or assign manually with `assignments/simulate` then `assignments/manual`
6. `GET /api/projects/{id}/assignments` to review the result

### Forgot password
1. `POST /api/auth/forgot-password`
2. The user receives a token (email or demo channel)
3. `POST /api/auth/reset-password` with the token + new password
4. Log in again with the new password

### Admin prepares master data
1. Log in as Admin
2. Create skills → create employees + assign skills
3. Create extra Manager accounts if needed
4. Lock an account with `PUT /api/users/{id}` and `status = Inactive`

---

## 7. Response conventions

Success:

```json
{
  "success": true,
  "message": "…",
  "data": {}
}
```

Paged lists live in `data`:

```json
{
  "page": 1,
  "size": 10,
  "total": 0,
  "totalPages": 0,
  "items": []
}
```

Common errors:
- `400` invalid data
- `401` not logged in / invalid token
- `403` logged in but wrong role
- `404` not found
- `409` business conflict (duplicate email, over capacity, skill still in use)
