-- Adds extra demo rows without deleting the current SmartSlot sample.
-- Safe to re-run: existing emails, skill names, and project names are skipped.

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

BEGIN TRANSACTION;

DECLARE @Now DATETIME2 = SYSUTCDATETIME();

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = N'TypeScript')
    INSERT INTO Skills (Name, Category, Description)
    VALUES (N'TypeScript', N'Frontend', N'Typed JavaScript for large frontend apps');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = N'Python')
    INSERT INTO Skills (Name, Category, Description)
    VALUES (N'Python', N'Data', N'Python for data processing and analytics');

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = N'Kubernetes')
    INSERT INTO Skills (Name, Category, Description)
    VALUES (N'Kubernetes', N'DevOps', N'Container orchestration for deployed services');

INSERT INTO Employees (FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status, CreatedAt)
SELECT v.FullName, v.Email, v.Department, v.JobTitle, v.WeeklyCapacityHours, v.Status, @Now
FROM (VALUES
    (N'Minh Pham BE4', N'minhpBE4@smartslot.local', N'Engineering', N'Backend Developer', 40.00, N'Active'),
    (N'Hoa Nguyen BE5', N'hoanBE5@smartslot.local', N'Engineering', N'Backend Developer', 40.00, N'Active'),
    (N'Khoa Tran BE6', N'khoatBE6@smartslot.local', N'Engineering', N'Backend Developer', 40.00, N'Active'),
    (N'Linh Vo BE7', N'linhvBE7@smartslot.local', N'Engineering', N'Backend Developer', 40.00, N'Active'),
    (N'Duc Hoang BE8', N'duchBE8@smartslot.local', N'Engineering', N'Backend Developer', 40.00, N'Active'),
    (N'Anh Le FE3', N'anhlFE3@smartslot.local', N'Engineering', N'Frontend Developer', 40.00, N'Active'),
    (N'Trang Pham FE4', N'trangpFE4@smartslot.local', N'Engineering', N'Frontend Developer', 32.00, N'Active'),
    (N'Huy Nguyen FE5', N'huynFE5@smartslot.local', N'Engineering', N'Frontend Developer', 40.00, N'Active'),
    (N'Bao Ngo FE6', N'baonFE6@smartslot.local', N'Engineering', N'Frontend Developer', 40.00, N'Inactive'),
    (N'Nhi Tran QA3', N'nhitQA3@smartslot.local', N'Quality', N'QA Engineer', 40.00, N'Active'),
    (N'Phuc Le QA4', N'phuclQA4@smartslot.local', N'Quality', N'QA Engineer', 40.00, N'Active'),
    (N'Quynh Do QA5', N'quynhdQA5@smartslot.local', N'Quality', N'QA Engineer', 32.00, N'Active'),
    (N'Son Vu BA3', N'sonvBA3@smartslot.local', N'Product', N'Business Analyst', 40.00, N'Active'),
    (N'Mai Hoang BA4', N'maihBA4@smartslot.local', N'Product', N'Business Analyst', 40.00, N'Active'),
    (N'Tuan Dang DO1', N'tuandDO1@smartslot.local', N'Platform', N'DevOps Engineer', 40.00, N'Active'),
    (N'Ha Pham DA1', N'hapDA1@smartslot.local', N'Data', N'Data Analyst', 40.00, N'Active')
) AS v(FullName, Email, Department, JobTitle, WeeklyCapacityHours, Status)
WHERE NOT EXISTS (SELECT 1 FROM Employees e WHERE e.Email = v.Email);

INSERT INTO EmployeeSkills (EmployeeId, SkillId, ProficiencyLevel, YearsOfExperience)
SELECT emp.Id, sk.Id, v.ProficiencyLevel, v.YearsOfExperience
FROM (VALUES
    (N'minhpBE4@smartslot.local', N'C Sharp', 5, 4.0),
    (N'minhpBE4@smartslot.local', N'Dot NET', 4, 4.0),
    (N'minhpBE4@smartslot.local', N'SQL Server', 3, 3.0),
    (N'minhpBE4@smartslot.local', N'Docker', 3, 2.0),
    (N'hoanBE5@smartslot.local', N'C Sharp', 4, 2.5),
    (N'hoanBE5@smartslot.local', N'Dot NET', 4, 2.5),
    (N'hoanBE5@smartslot.local', N'Azure', 3, 2.0),
    (N'khoatBE6@smartslot.local', N'C Sharp', 3, 1.5),
    (N'khoatBE6@smartslot.local', N'Dot NET', 3, 1.5),
    (N'khoatBE6@smartslot.local', N'SQL Server', 2, 1.0),
    (N'linhvBE7@smartslot.local', N'Java', 4, 4.0),
    (N'linhvBE7@smartslot.local', N'Spring', 4, 3.5),
    (N'linhvBE7@smartslot.local', N'SQL Server', 3, 3.0),
    (N'duchBE8@smartslot.local', N'Java', 5, 7.0),
    (N'duchBE8@smartslot.local', N'Spring', 5, 6.0),
    (N'duchBE8@smartslot.local', N'Docker', 3, 3.0),
    (N'anhlFE3@smartslot.local', N'React', 4, 3.0),
    (N'anhlFE3@smartslot.local', N'JavaScript', 5, 4.0),
    (N'anhlFE3@smartslot.local', N'TypeScript', 4, 3.0),
    (N'trangpFE4@smartslot.local', N'React', 3, 2.0),
    (N'trangpFE4@smartslot.local', N'JavaScript', 4, 2.5),
    (N'trangpFE4@smartslot.local', N'TypeScript', 3, 1.5),
    (N'huynFE5@smartslot.local', N'React', 3, 1.5),
    (N'huynFE5@smartslot.local', N'JavaScript', 3, 2.0),
    (N'baonFE6@smartslot.local', N'React', 4, 3.0),
    (N'baonFE6@smartslot.local', N'JavaScript', 4, 3.0),
    (N'nhitQA3@smartslot.local', N'Manual Testing', 4, 3.5),
    (N'nhitQA3@smartslot.local', N'Automation Testing', 4, 3.0),
    (N'phuclQA4@smartslot.local', N'Manual Testing', 3, 2.0),
    (N'phuclQA4@smartslot.local', N'Automation Testing', 2, 1.0),
    (N'quynhdQA5@smartslot.local', N'Manual Testing', 5, 5.0),
    (N'quynhdQA5@smartslot.local', N'Automation Testing', 3, 2.0),
    (N'sonvBA3@smartslot.local', N'Business Analysis', 4, 4.0),
    (N'sonvBA3@smartslot.local', N'SQL Server', 3, 2.0),
    (N'maihBA4@smartslot.local', N'Business Analysis', 3, 2.5),
    (N'tuandDO1@smartslot.local', N'Docker', 5, 4.0),
    (N'tuandDO1@smartslot.local', N'Azure', 4, 3.0),
    (N'tuandDO1@smartslot.local', N'Kubernetes', 4, 2.5),
    (N'tuandDO1@smartslot.local', N'SQL Server', 3, 2.0),
    (N'hapDA1@smartslot.local', N'Python', 4, 3.0),
    (N'hapDA1@smartslot.local', N'SQL Server', 4, 4.0)
) AS v(Email, SkillName, ProficiencyLevel, YearsOfExperience)
INNER JOIN Employees emp ON emp.Email = v.Email
INNER JOIN Skills sk ON sk.Name = v.SkillName
WHERE NOT EXISTS (
    SELECT 1
    FROM EmployeeSkills es
    WHERE es.EmployeeId = emp.Id AND es.SkillId = sk.Id
);

INSERT INTO EmployeeAvailabilities (EmployeeId, StartDate, EndDate, UnavailableHoursPerWeek, Reason)
SELECT emp.Id, v.StartDate, v.EndDate, v.UnavailableHoursPerWeek, v.Reason
FROM (VALUES
    (N'minhpBE4@smartslot.local', CAST('2027-03-02' AS DATE), CAST('2027-03-08' AS DATE), 8.00, N'Internal training'),
    (N'duchBE8@smartslot.local', CAST('2027-04-13' AS DATE), CAST('2027-04-19' AS DATE), 16.00, N'Annual leave'),
    (N'anhlFE3@smartslot.local', CAST('2027-01-19' AS DATE), CAST('2027-01-25' AS DATE), 8.00, N'Frontend conference'),
    (N'nhitQA3@smartslot.local', CAST('2027-02-09' AS DATE), CAST('2027-02-15' AS DATE), 12.00, N'Medical leave'),
    (N'tuandDO1@smartslot.local', CAST('2026-12-28' AS DATE), CAST('2027-01-03' AS DATE), 8.00, N'On-call recovery'),
    (N'hapDA1@smartslot.local', CAST('2027-05-04' AS DATE), CAST('2027-05-10' AS DATE), 8.00, N'Data workshop'),
    (N'hoanBE5@smartslot.local', CAST('2027-02-16' AS DATE), CAST('2027-02-22' AS DATE), 8.00, N'Family appointment')
) AS v(Email, StartDate, EndDate, UnavailableHoursPerWeek, Reason)
INNER JOIN Employees emp ON emp.Email = v.Email
WHERE NOT EXISTS (
    SELECT 1
    FROM EmployeeAvailabilities a
    WHERE a.EmployeeId = emp.Id
      AND a.StartDate = v.StartDate
      AND a.EndDate = v.EndDate
      AND a.Reason = v.Reason
);

IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = N'Claims Portal')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
    VALUES (N'Claims Portal', N'Insurance claims intake and review portal.', '2027-02-02', '2027-04-25', N'High', N'Planning', 720, @Now);

IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = N'Data Insights')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
    VALUES (N'Data Insights', N'Draft analytics workspace. Requirements are still being refined.', '2027-05-04', '2027-07-25', N'Medium', N'Draft', 480, @Now);

IF NOT EXISTS (SELECT 1 FROM Projects WHERE Name = N'Cloud Migration')
    INSERT INTO Projects (Name, Description, StartDate, EndDate, Priority, Status, EstimatedEffort, CreatedAt)
    VALUES (N'Cloud Migration', N'Move internal services to Azure with container deployment.', '2027-03-02', '2027-05-30', N'Medium', N'Planning', 400, @Now);

DECLARE @ClaimsPortal INT = (SELECT Id FROM Projects WHERE Name = N'Claims Portal');
DECLARE @DataInsights INT = (SELECT Id FROM Projects WHERE Name = N'Data Insights');
DECLARE @CloudMigration INT = (SELECT Id FROM Projects WHERE Name = N'Cloud Migration');

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @ClaimsPortal AND RoleName = N'Backend Developer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@ClaimsPortal, N'Backend Developer', 1, 20, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @ClaimsPortal AND RoleName = N'Frontend Developer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@ClaimsPortal, N'Frontend Developer', 1, 16, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @ClaimsPortal AND RoleName = N'QA Engineer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@ClaimsPortal, N'QA Engineer', 1, 12, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @DataInsights AND RoleName = N'Data Analyst')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@DataInsights, N'Data Analyst', 1, 20, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @DataInsights AND RoleName = N'Backend Developer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@DataInsights, N'Backend Developer', 1, 16, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @CloudMigration AND RoleName = N'DevOps Engineer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@CloudMigration, N'DevOps Engineer', 1, 20, 2.0, 1);

IF NOT EXISTS (SELECT 1 FROM ProjectRequirements WHERE ProjectId = @CloudMigration AND RoleName = N'Backend Developer')
    INSERT INTO ProjectRequirements (ProjectId, RoleName, RequiredHeadcount, RequiredHoursPerWeek, MinExperienceYears, IsMandatory)
    VALUES (@CloudMigration, N'Backend Developer', 1, 16, 3.0, 1);

INSERT INTO RequirementSkills (ProjectRequirementId, SkillId, RequiredLevel, Weight, IsMandatory)
SELECT req.Id, sk.Id, v.RequiredLevel, v.Weight, v.IsMandatory
FROM (VALUES
    (N'Claims Portal', N'Backend Developer', N'C Sharp', 4, 60.00, 1),
    (N'Claims Portal', N'Backend Developer', N'Dot NET', 3, 40.00, 1),
    (N'Claims Portal', N'Frontend Developer', N'React', 3, 60.00, 1),
    (N'Claims Portal', N'Frontend Developer', N'TypeScript', 3, 40.00, 0),
    (N'Claims Portal', N'QA Engineer', N'Manual Testing', 3, 100.00, 1),
    (N'Data Insights', N'Data Analyst', N'Python', 3, 50.00, 1),
    (N'Data Insights', N'Data Analyst', N'SQL Server', 3, 50.00, 1),
    (N'Data Insights', N'Backend Developer', N'C Sharp', 3, 100.00, 1),
    (N'Cloud Migration', N'DevOps Engineer', N'Docker', 3, 50.00, 1),
    (N'Cloud Migration', N'DevOps Engineer', N'Azure', 3, 50.00, 1),
    (N'Cloud Migration', N'Backend Developer', N'Java', 3, 50.00, 1),
    (N'Cloud Migration', N'Backend Developer', N'Spring', 3, 50.00, 1)
) AS v(ProjectName, RoleName, SkillName, RequiredLevel, Weight, IsMandatory)
INNER JOIN Projects p ON p.Name = v.ProjectName
INNER JOIN ProjectRequirements req ON req.ProjectId = p.Id AND req.RoleName = v.RoleName
INNER JOIN Skills sk ON sk.Name = v.SkillName
WHERE NOT EXISTS (
    SELECT 1
    FROM RequirementSkills rs
    WHERE rs.ProjectRequirementId = req.Id AND rs.SkillId = sk.Id
);

COMMIT TRANSACTION;

SELECT N'Skills' AS TableName, COUNT(*) AS Total FROM Skills
UNION ALL SELECT N'Employees', COUNT(*) FROM Employees
UNION ALL SELECT N'EmployeeSkills', COUNT(*) FROM EmployeeSkills
UNION ALL SELECT N'EmployeeAvailabilities', COUNT(*) FROM EmployeeAvailabilities
UNION ALL SELECT N'Projects', COUNT(*) FROM Projects
UNION ALL SELECT N'ProjectRequirements', COUNT(*) FROM ProjectRequirements
UNION ALL SELECT N'RequirementSkills', COUNT(*) FROM RequirementSkills;
