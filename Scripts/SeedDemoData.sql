-- SmartSlot demo seed.
-- Replaces leftover test rows with readable sample data.
-- Keeps the two default login accounts. Demo password remains hashed, never stored as plain text.
-- RefreshTokens and PasswordResetTokens are session tables and are cleared, not seeded.
-- After this script, generate recommendations from the API for HR Self Service, Warehouse System,
-- Customer Portal, Claims Portal, and Cloud Migration so scores and assignments come from the scoring engine.
-- Then mark Warehouse System as Completed and keep Mobile Banking and Data Insights as Draft.

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

BEGIN TRANSACTION;

DELETE FROM AssignmentDecisions;
DELETE FROM ProjectAssignments;
DELETE FROM RecommendationMembers;
DELETE FROM TeamRecommendations WHERE ParentRecommendationId IS NOT NULL;
DELETE FROM TeamRecommendations;
DELETE FROM RecommendationRuns;
DELETE FROM RequirementSkills;
DELETE FROM ProjectRequirements;
DELETE FROM Projects;
DELETE FROM EmployeeAvailabilities;
DELETE FROM EmployeeSkills;
DELETE FROM Employees;
DELETE FROM Skills;
DELETE FROM PasswordResetTokens;
DELETE FROM RefreshTokens;
DELETE FROM Users WHERE Id NOT IN (1, 2);

UPDATE Users
SET FullName = N'Default Project Manager',
    Email = N'manager@smartslot.local',
    Role = N'Manager',
    Status = N'Active',
    FailedLoginCount = 0,
    LockoutEndAt = NULL,
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = 1;

UPDATE Users
SET FullName = N'Default Admin',
    Email = N'admin@smartslot.local',
    Role = N'Admin',
    Status = N'Active',
    FailedLoginCount = 0,
    LockoutEndAt = NULL,
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = 2;

DECLARE @PasswordHash NVARCHAR(255) = N'$2a$11$/mbR6fwcmC.dEzwIyc/uzOb3mAKxBuauuid1Sirq4ecLSqD/DOXa2';
DECLARE @Now DATETIME2 = SYSUTCDATETIME();

INSERT INTO Users (FullName, Email, PasswordHash, Role, Status, FailedLoginCount, CreatedAt)
VALUES
    (N'Anna Nguyen', N'anna.manager@smartslot.local', @PasswordHash, N'Manager', N'Active', 0, @Now),
    (N'Brian Tran', N'brian.manager@smartslot.local', @PasswordHash, N'Manager', N'Inactive', 0, @Now),
    (N'Clara Le', N'clara.admin@smartslot.local', @PasswordHash, N'Admin', N'Active', 0, @Now);

INSERT INTO Skills (Name, Category, Description)
VALUES
    (N'C Sharp', N'Backend', N'C# language for backend services'),
    (N'Dot NET', N'Backend', N'.NET application development'),
    (N'Java', N'Backend', N'Java language for backend services'),
    (N'Spring', N'Backend', N'Spring framework for Java services'),
    (N'SQL Server', N'Database', N'Relational database design and queries'),
    (N'React', N'Frontend', N'React user interface development'),
    (N'JavaScript', N'Frontend', N'JavaScript for web applications'),
    (N'Manual Testing', N'QA', N'Manual test design and execution'),
    (N'Automation Testing', N'QA', N'Automated UI and API testing'),
    (N'Business Analysis', N'BA', N'Requirement analysis and process mapping'),
    (N'Docker', N'DevOps', N'Container packaging and local deployment'),
    (N'Azure', N'Cloud', N'Azure hosting and cloud services'),
    (N'TypeScript', N'Frontend', N'Typed JavaScript for large frontend apps'),
    (N'Python', N'Data', N'Python for data processing and analytics'),
    (N'Kubernetes', N'DevOps', N'Container orchestration for deployed services');

DECLARE @JohnBe1 INT, @JohnBe2 INT, @JaneBe3 INT, @JaneFe1 INT, @PeterFe2 INT;
DECLARE @MaryQa1 INT, @MaryQa2 INT, @DavidBa1 INT, @LisaBa2 INT;

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'John Doe BE1', N'johndBE1@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now);
SET @JohnBe1 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'John Smith BE2', N'johnsBE2@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now);
SET @JohnBe2 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Jane Doe BE3', N'janedBE3@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now);
SET @JaneBe3 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Jane Smith FE1', N'janesFE1@smartslot.local', N'Engineering', N'Frontend Developer', 40, N'Active', @Now);
SET @JaneFe1 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Peter Tran FE2', N'petertFE2@smartslot.local', N'Engineering', N'Frontend Developer', 40, N'Active', @Now);
SET @PeterFe2 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Mary Lee QA1', N'marylQA1@smartslot.local', N'Quality', N'QA Engineer', 40, N'Active', @Now);
SET @MaryQa1 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Mary Ann QA2', N'maryaQA2@smartslot.local', N'Quality', N'QA Engineer', 32, N'Active', @Now);
SET @MaryQa2 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'David Kim BA1', N'davidkBA1@smartslot.local', N'Product', N'Business Analyst', 40, N'Active', @Now);
SET @DavidBa1 = SCOPE_IDENTITY();

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES (N'Lisa Wong BA2', N'lisawBA2@smartslot.local', N'Product', N'Business Analyst', 40, N'Inactive', @Now);
SET @LisaBa2 = SCOPE_IDENTITY();

INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, YearsOfExperience)
SELECT e.EmployeeId, s.Id, e.ProficiencyLevel, e.YearsOfExperience
FROM (VALUES
    (@JohnBe1, N'C Sharp', 5, 5.0),
    (@JohnBe1, N'Dot NET', 5, 5.0),
    (@JohnBe1, N'SQL Server', 4, 4.0),
    (@JohnBe1, N'Docker', 3, 2.0),
    (@JohnBe2, N'Java', 5, 6.0),
    (@JohnBe2, N'Spring', 4, 5.0),
    (@JohnBe2, N'SQL Server', 4, 5.0),
    (@JohnBe2, N'Docker', 3, 3.0),
    (@JaneBe3, N'C Sharp', 4, 3.0),
    (@JaneBe3, N'Dot NET', 4, 3.0),
    (@JaneBe3, N'Azure', 3, 2.0),
    (@JaneBe3, N'SQL Server', 3, 3.0),
    (@JaneFe1, N'React', 5, 4.0),
    (@JaneFe1, N'JavaScript', 5, 5.0),
    (@PeterFe2, N'React', 4, 3.0),
    (@PeterFe2, N'JavaScript', 4, 3.5),
    (@PeterFe2, N'C Sharp', 2, 1.0),
    (@MaryQa1, N'Manual Testing', 5, 4.0),
    (@MaryQa1, N'Automation Testing', 4, 3.0),
    (@MaryQa1, N'SQL Server', 3, 2.0),
    (@MaryQa2, N'Manual Testing', 4, 3.0),
    (@MaryQa2, N'Automation Testing', 3, 2.0),
    (@DavidBa1, N'Business Analysis', 5, 6.0),
    (@DavidBa1, N'SQL Server', 3, 3.0),
    (@LisaBa2, N'Business Analysis', 3, 2.0)
) AS e(EmployeeId, SkillName, ProficiencyLevel, YearsOfExperience)
INNER JOIN Skills s ON s.Name = e.SkillName;

INSERT INTO EmployeeAvailabilities (EmployeeId, StartDate, EndDate, UnavailableHoursPerWeek, Reason)
VALUES
    (@MaryQa1, '2027-01-12', '2027-01-18', 16, N'Annual leave'),
    (@PeterFe2, '2027-01-05', '2027-01-11', 8, N'React training'),
    (@JaneBe3, '2026-12-28', '2027-01-03', 8, N'Family appointment'),
    (@JohnBe2, '2026-10-12', '2026-10-18', 8, N'Internal workshop'),
    (@DavidBa1, '2027-02-02', '2027-02-08', 20, N'Business trip');

DECLARE @MinhBe4 INT, @HoaBe5 INT, @KhoaBe6 INT, @LinhBe7 INT, @DucBe8 INT;
DECLARE @AnhFe3 INT, @TrangFe4 INT, @HuyFe5 INT, @BaoFe6 INT;
DECLARE @NhiQa3 INT, @PhucQa4 INT, @QuynhQa5 INT;
DECLARE @SonBa3 INT, @MaiBa4 INT, @TuanDo1 INT, @HaDa1 INT;

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
VALUES
    (N'Minh Pham BE4', N'minhpBE4@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now),
    (N'Hoa Nguyen BE5', N'hoanBE5@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now),
    (N'Khoa Tran BE6', N'khoatBE6@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now),
    (N'Linh Vo BE7', N'linhvBE7@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now),
    (N'Duc Hoang BE8', N'duchBE8@smartslot.local', N'Engineering', N'Backend Developer', 40, N'Active', @Now),
    (N'Anh Le FE3', N'anhlFE3@smartslot.local', N'Engineering', N'Frontend Developer', 40, N'Active', @Now),
    (N'Trang Pham FE4', N'trangpFE4@smartslot.local', N'Engineering', N'Frontend Developer', 32, N'Active', @Now),
    (N'Huy Nguyen FE5', N'huynFE5@smartslot.local', N'Engineering', N'Frontend Developer', 40, N'Active', @Now),
    (N'Bao Ngo FE6', N'baonFE6@smartslot.local', N'Engineering', N'Frontend Developer', 40, N'Inactive', @Now),
    (N'Nhi Tran QA3', N'nhitQA3@smartslot.local', N'Quality', N'QA Engineer', 40, N'Active', @Now),
    (N'Phuc Le QA4', N'phuclQA4@smartslot.local', N'Quality', N'QA Engineer', 40, N'Active', @Now),
    (N'Quynh Do QA5', N'quynhdQA5@smartslot.local', N'Quality', N'QA Engineer', 32, N'Active', @Now),
    (N'Son Vu BA3', N'sonvBA3@smartslot.local', N'Product', N'Business Analyst', 40, N'Active', @Now),
    (N'Mai Hoang BA4', N'maihBA4@smartslot.local', N'Product', N'Business Analyst', 40, N'Active', @Now),
    (N'Tuan Dang DO1', N'tuandDO1@smartslot.local', N'Platform', N'DevOps Engineer', 40, N'Active', @Now),
    (N'Ha Pham DA1', N'hapDA1@smartslot.local', N'Data', N'Data Analyst', 40, N'Active', @Now);

SELECT @MinhBe4 = Id FROM Employees WHERE Email = N'minhpBE4@smartslot.local';
SELECT @HoaBe5 = Id FROM Employees WHERE Email = N'hoanBE5@smartslot.local';
SELECT @KhoaBe6 = Id FROM Employees WHERE Email = N'khoatBE6@smartslot.local';
SELECT @LinhBe7 = Id FROM Employees WHERE Email = N'linhvBE7@smartslot.local';
SELECT @DucBe8 = Id FROM Employees WHERE Email = N'duchBE8@smartslot.local';
SELECT @AnhFe3 = Id FROM Employees WHERE Email = N'anhlFE3@smartslot.local';
SELECT @TrangFe4 = Id FROM Employees WHERE Email = N'trangpFE4@smartslot.local';
SELECT @HuyFe5 = Id FROM Employees WHERE Email = N'huynFE5@smartslot.local';
SELECT @BaoFe6 = Id FROM Employees WHERE Email = N'baonFE6@smartslot.local';
SELECT @NhiQa3 = Id FROM Employees WHERE Email = N'nhitQA3@smartslot.local';
SELECT @PhucQa4 = Id FROM Employees WHERE Email = N'phuclQA4@smartslot.local';
SELECT @QuynhQa5 = Id FROM Employees WHERE Email = N'quynhdQA5@smartslot.local';
SELECT @SonBa3 = Id FROM Employees WHERE Email = N'sonvBA3@smartslot.local';
SELECT @MaiBa4 = Id FROM Employees WHERE Email = N'maihBA4@smartslot.local';
SELECT @TuanDo1 = Id FROM Employees WHERE Email = N'tuandDO1@smartslot.local';
SELECT @HaDa1 = Id FROM Employees WHERE Email = N'hapDA1@smartslot.local';

INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, YearsOfExperience)
SELECT e.EmployeeId, s.Id, e.ProficiencyLevel, e.YearsOfExperience
FROM (VALUES
    (@MinhBe4, N'C Sharp', 5, 4.0),
    (@MinhBe4, N'Dot NET', 4, 4.0),
    (@MinhBe4, N'SQL Server', 3, 3.0),
    (@MinhBe4, N'Docker', 3, 2.0),
    (@HoaBe5, N'C Sharp', 4, 2.5),
    (@HoaBe5, N'Dot NET', 4, 2.5),
    (@HoaBe5, N'Azure', 3, 2.0),
    (@KhoaBe6, N'C Sharp', 3, 1.5),
    (@KhoaBe6, N'Dot NET', 3, 1.5),
    (@KhoaBe6, N'SQL Server', 2, 1.0),
    (@LinhBe7, N'Java', 4, 4.0),
    (@LinhBe7, N'Spring', 4, 3.5),
    (@LinhBe7, N'SQL Server', 3, 3.0),
    (@DucBe8, N'Java', 5, 7.0),
    (@DucBe8, N'Spring', 5, 6.0),
    (@DucBe8, N'Docker', 3, 3.0),
    (@AnhFe3, N'React', 4, 3.0),
    (@AnhFe3, N'JavaScript', 5, 4.0),
    (@AnhFe3, N'TypeScript', 4, 3.0),
    (@TrangFe4, N'React', 3, 2.0),
    (@TrangFe4, N'JavaScript', 4, 2.5),
    (@TrangFe4, N'TypeScript', 3, 1.5),
    (@HuyFe5, N'React', 3, 1.5),
    (@HuyFe5, N'JavaScript', 3, 2.0),
    (@BaoFe6, N'React', 4, 3.0),
    (@BaoFe6, N'JavaScript', 4, 3.0),
    (@NhiQa3, N'Manual Testing', 4, 3.5),
    (@NhiQa3, N'Automation Testing', 4, 3.0),
    (@PhucQa4, N'Manual Testing', 3, 2.0),
    (@PhucQa4, N'Automation Testing', 2, 1.0),
    (@QuynhQa5, N'Manual Testing', 5, 5.0),
    (@QuynhQa5, N'Automation Testing', 3, 2.0),
    (@SonBa3, N'Business Analysis', 4, 4.0),
    (@SonBa3, N'SQL Server', 3, 2.0),
    (@MaiBa4, N'Business Analysis', 3, 2.5),
    (@TuanDo1, N'Docker', 5, 4.0),
    (@TuanDo1, N'Azure', 4, 3.0),
    (@TuanDo1, N'Kubernetes', 4, 2.5),
    (@TuanDo1, N'SQL Server', 3, 2.0),
    (@HaDa1, N'Python', 4, 3.0),
    (@HaDa1, N'SQL Server', 4, 4.0)
) AS e(EmployeeId, SkillName, ProficiencyLevel, YearsOfExperience)
INNER JOIN Skills s ON s.Name = e.SkillName;

INSERT INTO EmployeeAvailabilities (EmployeeId, StartDate, EndDate, UnavailableHoursPerWeek, Reason)
VALUES
    (@MinhBe4, '2027-03-02', '2027-03-08', 8, N'Internal training'),
    (@DucBe8, '2027-04-13', '2027-04-19', 16, N'Annual leave'),
    (@AnhFe3, '2027-01-19', '2027-01-25', 8, N'Frontend conference'),
    (@NhiQa3, '2027-02-09', '2027-02-15', 12, N'Medical leave'),
    (@TuanDo1, '2026-12-28', '2027-01-03', 8, N'On-call recovery'),
    (@HaDa1, '2027-05-04', '2027-05-10', 8, N'Data workshop'),
    (@HoaBe5, '2027-02-16', '2027-02-22', 8, N'Family appointment');

DECLARE @CustomerPortal INT, @MobileBanking INT, @HrSelfService INT, @Warehouse INT, @LegacyMigration INT;
DECLARE @ClaimsPortal INT, @DataInsights INT, @CloudMigration INT;

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Customer Portal', N'Build the customer self-service portal.', '2027-01-05', '2027-03-28', N'High', N'Planning', 960, @Now);
SET @CustomerPortal = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Mobile Banking', N'Draft mobile banking upgrade. Requirements are not final.', '2027-04-06', '2027-06-27', N'Medium', N'Draft', 640, @Now);
SET @MobileBanking = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'HR Self Service', N'Internal HR request and leave portal.', '2026-12-21', '2027-02-28', N'High', N'Planning', 560, @Now);
SET @HrSelfService = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Warehouse System', N'Completed warehouse tracking release.', '2026-10-05', '2026-11-29', N'Medium', N'Planning', 320, @Now);
SET @Warehouse = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Legacy Migration', N'Cancelled migration of the old reporting tool.', '2026-09-01', '2026-10-31', N'Low', N'Cancelled', 240, @Now);
SET @LegacyMigration = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Claims Portal', N'Insurance claims intake and review portal.', '2027-02-02', '2027-04-25', N'High', N'Planning', 720, @Now);
SET @ClaimsPortal = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Data Insights', N'Draft analytics workspace. Requirements are still being refined.', '2027-05-04', '2027-07-25', N'Medium', N'Draft', 480, @Now);
SET @DataInsights = SCOPE_IDENTITY();

INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
VALUES (N'Cloud Migration', N'Move internal services to Azure with container deployment.', '2027-03-02', '2027-05-30', N'Medium', N'Planning', 400, @Now);
SET @CloudMigration = SCOPE_IDENTITY();

DECLARE @ReqCustomerBe INT, @ReqCustomerFe INT, @ReqCustomerQa INT;
DECLARE @ReqMobileBe INT, @ReqHrBe INT, @ReqHrQa INT, @ReqWarehouseBe INT, @ReqWarehouseFe INT, @ReqLegacyBa INT;
DECLARE @ReqClaimsBe INT, @ReqClaimsFe INT, @ReqClaimsQa INT;
DECLARE @ReqDataDa INT, @ReqDataBe INT, @ReqCloudDo INT, @ReqCloudBe INT;

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@CustomerPortal, N'Backend Developer', 2, 20, 2.0, 1);
SET @ReqCustomerBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@CustomerPortal, N'Frontend Developer', 1, 20, 2.0, 1);
SET @ReqCustomerFe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@CustomerPortal, N'QA Engineer', 1, 15, 2.0, 1);
SET @ReqCustomerQa = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@MobileBanking, N'Backend Developer', 1, 20, 3.0, 1);
SET @ReqMobileBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@HrSelfService, N'Backend Developer', 1, 20, 2.0, 1);
SET @ReqHrBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@HrSelfService, N'QA Engineer', 1, 15, 2.0, 1);
SET @ReqHrQa = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@Warehouse, N'Backend Developer', 1, 16, 3.0, 1);
SET @ReqWarehouseBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@Warehouse, N'Frontend Developer', 1, 16, 2.0, 1);
SET @ReqWarehouseFe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@LegacyMigration, N'Business Analyst', 1, 12, 2.0, 1);
SET @ReqLegacyBa = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@ClaimsPortal, N'Backend Developer', 1, 20, 2.0, 1);
SET @ReqClaimsBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@ClaimsPortal, N'Frontend Developer', 1, 16, 2.0, 1);
SET @ReqClaimsFe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@ClaimsPortal, N'QA Engineer', 1, 12, 2.0, 1);
SET @ReqClaimsQa = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@DataInsights, N'Data Analyst', 1, 20, 2.0, 1);
SET @ReqDataDa = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@DataInsights, N'Backend Developer', 1, 16, 2.0, 1);
SET @ReqDataBe = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@CloudMigration, N'DevOps Engineer', 1, 20, 2.0, 1);
SET @ReqCloudDo = SCOPE_IDENTITY();

INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
VALUES (@CloudMigration, N'Backend Developer', 1, 16, 3.0, 1);
SET @ReqCloudBe = SCOPE_IDENTITY();

INSERT INTO RequirementSkills (ProjectRequirementId, SkillId, RequiredLevel, Weight, IsMandatory)
SELECT r.RequirementId, s.Id, r.RequiredLevel, r.Weight, r.IsMandatory
FROM (VALUES
    (@ReqCustomerBe, N'C Sharp', 4, 60.00, 1),
    (@ReqCustomerBe, N'Dot NET', 3, 40.00, 1),
    (@ReqCustomerFe, N'React', 4, 70.00, 1),
    (@ReqCustomerFe, N'JavaScript', 3, 30.00, 0),
    (@ReqCustomerQa, N'Manual Testing', 3, 50.00, 1),
    (@ReqCustomerQa, N'Automation Testing', 3, 50.00, 0),
    (@ReqMobileBe, N'Java', 4, 50.00, 1),
    (@ReqMobileBe, N'Spring', 3, 50.00, 1),
    (@ReqHrBe, N'C Sharp', 3, 50.00, 1),
    (@ReqHrBe, N'SQL Server', 3, 50.00, 0),
    (@ReqHrQa, N'Manual Testing', 3, 100.00, 1),
    (@ReqWarehouseBe, N'Java', 4, 60.00, 1),
    (@ReqWarehouseBe, N'Spring', 3, 40.00, 1),
    (@ReqWarehouseFe, N'React', 3, 100.00, 1),
    (@ReqLegacyBa, N'Business Analysis', 3, 100.00, 1),
    (@ReqClaimsBe, N'C Sharp', 4, 60.00, 1),
    (@ReqClaimsBe, N'Dot NET', 3, 40.00, 1),
    (@ReqClaimsFe, N'React', 3, 60.00, 1),
    (@ReqClaimsFe, N'TypeScript', 3, 40.00, 0),
    (@ReqClaimsQa, N'Manual Testing', 3, 100.00, 1),
    (@ReqDataDa, N'Python', 3, 50.00, 1),
    (@ReqDataDa, N'SQL Server', 3, 50.00, 1),
    (@ReqDataBe, N'C Sharp', 3, 100.00, 1),
    (@ReqCloudDo, N'Docker', 3, 50.00, 1),
    (@ReqCloudDo, N'Azure', 3, 50.00, 1),
    (@ReqCloudBe, N'Java', 3, 50.00, 1),
    (@ReqCloudBe, N'Spring', 3, 50.00, 1)
) AS r(RequirementId, SkillName, RequiredLevel, Weight, IsMandatory)
INNER JOIN Skills s ON s.Name = r.SkillName;

COMMIT TRANSACTION;

SELECT N'Users' AS TableName, COUNT(*) AS Total FROM Users
UNION ALL SELECT N'Skills', COUNT(*) FROM Skills
UNION ALL SELECT N'Employees', COUNT(*) FROM Employees
UNION ALL SELECT N'EmployeeSkills', COUNT(*) FROM EmployeeSkills
UNION ALL SELECT N'EmployeeAvailabilities', COUNT(*) FROM EmployeeAvailabilities
UNION ALL SELECT N'Projects', COUNT(*) FROM Projects
UNION ALL SELECT N'ProjectRequirements', COUNT(*) FROM ProjectRequirements
UNION ALL SELECT N'RequirementSkills', COUNT(*) FROM RequirementSkills;
