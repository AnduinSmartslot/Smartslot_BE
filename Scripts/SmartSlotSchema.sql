-- SmartSlot database schema exported from SSMS.
-- Local testing only. Do not run this script against the live MonsterASP database.
-- Creates SmartSlotDB if needed, then recreates tables, indexes, defaults, foreign keys, and checks.
-- Run this script before SmartSlotData.sql.
-- Local file paths from the SSMS export are omitted so the script can run on another SQL Server.

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF DB_ID(N'SmartSlotDB') IS NULL
BEGIN
    CREATE DATABASE [SmartSlotDB];
END
GO
ALTER DATABASE [SmartSlotDB] SET COMPATIBILITY_LEVEL = 170;
GO
USE [SmartSlotDB];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.AssignmentDecisions', N'U') IS NOT NULL DROP TABLE [dbo].[AssignmentDecisions];
IF OBJECT_ID(N'dbo.ProjectAssignments', N'U') IS NOT NULL DROP TABLE [dbo].[ProjectAssignments];
IF OBJECT_ID(N'dbo.RecommendationMembers', N'U') IS NOT NULL DROP TABLE [dbo].[RecommendationMembers];
IF OBJECT_ID(N'dbo.TeamRecommendations', N'U') IS NOT NULL DROP TABLE [dbo].[TeamRecommendations];
IF OBJECT_ID(N'dbo.RecommendationRuns', N'U') IS NOT NULL DROP TABLE [dbo].[RecommendationRuns];
IF OBJECT_ID(N'dbo.RequirementSkills', N'U') IS NOT NULL DROP TABLE [dbo].[RequirementSkills];
IF OBJECT_ID(N'dbo.ProjectRequirements', N'U') IS NOT NULL DROP TABLE [dbo].[ProjectRequirements];
IF OBJECT_ID(N'dbo.Projects', N'U') IS NOT NULL DROP TABLE [dbo].[Projects];
IF OBJECT_ID(N'dbo.EmployeeAvailabilities', N'U') IS NOT NULL DROP TABLE [dbo].[EmployeeAvailabilities];
IF OBJECT_ID(N'dbo.EmployeeSkills', N'U') IS NOT NULL DROP TABLE [dbo].[EmployeeSkills];
IF OBJECT_ID(N'dbo.Employees', N'U') IS NOT NULL DROP TABLE [dbo].[Employees];
IF OBJECT_ID(N'dbo.Skills', N'U') IS NOT NULL DROP TABLE [dbo].[Skills];
IF OBJECT_ID(N'dbo.PasswordResetTokens', N'U') IS NOT NULL DROP TABLE [dbo].[PasswordResetTokens];
IF OBJECT_ID(N'dbo.RefreshTokens', N'U') IS NOT NULL DROP TABLE [dbo].[RefreshTokens];
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE [dbo].[Users];
IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NOT NULL DROP TABLE [dbo].[__EFMigrationsHistory];
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AssignmentDecisions]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AssignmentDecisions](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TeamRecommendationId] [int] NOT NULL,
	[ManagerId] [int] NOT NULL,
	[Decision] [nvarchar](30) NOT NULL,
	[Note] [nvarchar](max) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_AssignmentDecisions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EmployeeAvailabilities]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmployeeAvailabilities](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EmployeeId] [int] NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NOT NULL,
	[UnavailableHoursPerWeek] [decimal](5, 2) NOT NULL,
	[Reason] [nvarchar](255) NULL,
 CONSTRAINT [PK_EmployeeAvailabilities] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Employees]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employees](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[Department] [nvarchar](100) NOT NULL,
	[JobTitle] [nvarchar](100) NOT NULL,
	[WeeklyCapacityHours] [decimal](5, 2) NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EmployeeSkills]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmployeeSkills](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EmployeeId] [int] NOT NULL,
	[SkillId] [int] NOT NULL,
	[ProficiencyLevel] [int] NOT NULL,
	[YearsOfExperience] [decimal](4, 1) NOT NULL,
 CONSTRAINT [PK_EmployeeSkills] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PasswordResetTokens]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PasswordResetTokens](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[TokenHash] [nvarchar](255) NOT NULL,
	[ExpiresAt] [datetime2](7) NOT NULL,
	[UsedAt] [datetime2](7) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_PasswordResetTokens] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectAssignments]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectAssignments](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProjectId] [int] NOT NULL,
	[EmployeeId] [int] NOT NULL,
	[ProjectRequirementId] [int] NOT NULL,
	[TeamRecommendationId] [int] NULL,
	[AllocatedHoursPerWeek] [decimal](5, 2) NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_ProjectAssignments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectRequirements]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectRequirements](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProjectId] [int] NOT NULL,
	[RoleName] [nvarchar](100) NOT NULL,
	[RequiredHeadcount] [int] NOT NULL,
	[RequiredHoursPerWeek] [decimal](5, 2) NOT NULL,
	[MinExperienceYears] [decimal](4, 1) NOT NULL,
	[IsMandatory] [bit] NOT NULL,
 CONSTRAINT [PK_ProjectRequirements] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Projects]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Projects](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NOT NULL,
	[Priority] [nvarchar](30) NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[EstimatedEffort] [decimal](10, 2) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RecommendationMembers]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecommendationMembers](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TeamRecommendationId] [int] NOT NULL,
	[EmployeeId] [int] NOT NULL,
	[ProjectRequirementId] [int] NOT NULL,
	[AllocatedHoursPerWeek] [decimal](5, 2) NOT NULL,
	[PeakUtilization] [decimal](5, 2) NOT NULL,
	[IndividualScore] [decimal](5, 2) NOT NULL,
	[SkillScore] [decimal](5, 2) NOT NULL,
	[AvailabilityScore] [decimal](5, 2) NOT NULL,
	[ExperienceScore] [decimal](5, 2) NOT NULL,
	[DeadlineScore] [decimal](5, 2) NOT NULL,
 CONSTRAINT [PK_RecommendationMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RecommendationRuns]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecommendationRuns](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProjectId] [int] NOT NULL,
	[AlgorithmVersion] [nvarchar](50) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[InputSnapshot] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_RecommendationRuns] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RefreshTokens]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RefreshTokens](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[TokenHash] [nvarchar](255) NOT NULL,
	[ExpiresAt] [datetime2](7) NOT NULL,
	[RevokedAt] [datetime2](7) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_RefreshTokens] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RequirementSkills]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RequirementSkills](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProjectRequirementId] [int] NOT NULL,
	[SkillId] [int] NOT NULL,
	[RequiredLevel] [int] NOT NULL,
	[Weight] [decimal](5, 2) NOT NULL,
	[IsMandatory] [bit] NOT NULL,
 CONSTRAINT [PK_RequirementSkills] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Skills]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Skills](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Category] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](500) NULL,
 CONSTRAINT [PK_Skills] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TeamRecommendations]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TeamRecommendations](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RecommendationRunId] [int] NOT NULL,
	[ParentRecommendationId] [int] NULL,
	[Rank] [int] NOT NULL,
	[IsPartialTeam] [bit] NOT NULL,
	[TotalScore] [decimal](5, 2) NOT NULL,
	[AverageIndividualScore] [decimal](5, 2) NOT NULL,
	[WorkloadBalanceScore] [decimal](5, 2) NOT NULL,
	[Explanation] [nvarchar](max) NULL,
	[Status] [nvarchar](30) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_TeamRecommendations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/26/2026 5:29:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[Role] [nvarchar](30) NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[FailedLoginCount] [int] NOT NULL,
	[LastLoginAt] [datetime2](7) NULL,
	[LockoutEndAt] [datetime2](7) NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_AssignmentDecisions_ManagerId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_AssignmentDecisions_ManagerId] ON [dbo].[AssignmentDecisions]
(
	[ManagerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AssignmentDecisions_TeamRecommendationId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_AssignmentDecisions_TeamRecommendationId] ON [dbo].[AssignmentDecisions]
(
	[TeamRecommendationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_EmployeeAvailabilities_Emp_Dates]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_EmployeeAvailabilities_Emp_Dates] ON [dbo].[EmployeeAvailabilities]
(
	[EmployeeId] ASC,
	[StartDate] ASC,
	[EndDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Employees_Status]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_Employees_Status] ON [dbo].[Employees]
(
	[Status] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Employees_Email]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Employees_Email] ON [dbo].[Employees]
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_EmployeeSkills_SkillId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_EmployeeSkills_SkillId] ON [dbo].[EmployeeSkills]
(
	[SkillId] ASC,
	[ProficiencyLevel] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_EmployeeSkills_EmployeeId_SkillId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_EmployeeSkills_EmployeeId_SkillId] ON [dbo].[EmployeeSkills]
(
	[EmployeeId] ASC,
	[SkillId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_PasswordResetTokens_UserId_ExpiresAt]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_PasswordResetTokens_UserId_ExpiresAt] ON [dbo].[PasswordResetTokens]
(
	[UserId] ASC,
	[ExpiresAt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_PasswordResetTokens_TokenHash]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_PasswordResetTokens_TokenHash] ON [dbo].[PasswordResetTokens]
(
	[TokenHash] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ProjectAssignments_Emp_Status_Dates]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_ProjectAssignments_Emp_Status_Dates] ON [dbo].[ProjectAssignments]
(
	[EmployeeId] ASC,
	[Status] ASC,
	[StartDate] ASC,
	[EndDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ProjectAssignments_Project_Status]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_ProjectAssignments_Project_Status] ON [dbo].[ProjectAssignments]
(
	[ProjectId] ASC,
	[Status] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ProjectAssignments_ProjectRequirementId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_ProjectAssignments_ProjectRequirementId] ON [dbo].[ProjectAssignments]
(
	[ProjectRequirementId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ProjectAssignments_TeamRecommendationId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_ProjectAssignments_TeamRecommendationId] ON [dbo].[ProjectAssignments]
(
	[TeamRecommendationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_ProjectRequirements_ProjectId_RoleName]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_ProjectRequirements_ProjectId_RoleName] ON [dbo].[ProjectRequirements]
(
	[ProjectId] ASC,
	[RoleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecommendationMembers_EmployeeId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_RecommendationMembers_EmployeeId] ON [dbo].[RecommendationMembers]
(
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecommendationMembers_ProjectRequirementId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_RecommendationMembers_ProjectRequirementId] ON [dbo].[RecommendationMembers]
(
	[ProjectRequirementId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_RecommendationMembers_RecommendationId_EmployeeId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_RecommendationMembers_RecommendationId_EmployeeId] ON [dbo].[RecommendationMembers]
(
	[TeamRecommendationId] ASC,
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecommendationRuns_Project_CreatedAt]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_RecommendationRuns_Project_CreatedAt] ON [dbo].[RecommendationRuns]
(
	[ProjectId] ASC,
	[CreatedAt] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RefreshTokens_UserId_ExpiresAt]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_UserId_ExpiresAt] ON [dbo].[RefreshTokens]
(
	[UserId] ASC,
	[ExpiresAt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_RefreshTokens_TokenHash]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_RefreshTokens_TokenHash] ON [dbo].[RefreshTokens]
(
	[TokenHash] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RequirementSkills_SkillId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_RequirementSkills_SkillId] ON [dbo].[RequirementSkills]
(
	[SkillId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_RequirementSkills_RequirementId_SkillId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_RequirementSkills_RequirementId_SkillId] ON [dbo].[RequirementSkills]
(
	[ProjectRequirementId] ASC,
	[SkillId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Skills_Name]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Skills_Name] ON [dbo].[Skills]
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_TeamRecommendations_ParentRecommendationId]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_TeamRecommendations_ParentRecommendationId] ON [dbo].[TeamRecommendations]
(
	[ParentRecommendationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_TeamRecommendations_Run_Partial_Rank]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_TeamRecommendations_Run_Partial_Rank] ON [dbo].[TeamRecommendations]
(
	[RecommendationRunId] ASC,
	[IsPartialTeam] ASC,
	[Rank] ASC
)
WHERE ([ParentRecommendationId] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Users_Status]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE NONCLUSTERED INDEX [IX_Users_Status] ON [dbo].[Users]
(
	[Status] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Users_Email]    Script Date: 12/26/2026 5:29:53 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Users_Email] ON [dbo].[Users]
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AssignmentDecisions] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Employees] ADD  DEFAULT ((40.0)) FOR [WeeklyCapacityHours]
GO
ALTER TABLE [dbo].[Employees] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PasswordResetTokens] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[ProjectAssignments] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[ProjectRequirements] ADD  DEFAULT (CONVERT([bit],(1))) FOR [IsMandatory]
GO
ALTER TABLE [dbo].[Projects] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RecommendationRuns] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RefreshTokens] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[TeamRecommendations] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsPartialTeam]
GO
ALTER TABLE [dbo].[TeamRecommendations] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((0)) FOR [FailedLoginCount]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (N'') FOR [PasswordHash]
GO
ALTER TABLE [dbo].[AssignmentDecisions]  WITH CHECK ADD  CONSTRAINT [FK_AssignmentDecisions_TeamRecommendations_TeamRecommendationId] FOREIGN KEY([TeamRecommendationId])
REFERENCES [dbo].[TeamRecommendations] ([Id])
GO
ALTER TABLE [dbo].[AssignmentDecisions] CHECK CONSTRAINT [FK_AssignmentDecisions_TeamRecommendations_TeamRecommendationId]
GO
ALTER TABLE [dbo].[AssignmentDecisions]  WITH CHECK ADD  CONSTRAINT [FK_AssignmentDecisions_Users_ManagerId] FOREIGN KEY([ManagerId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[AssignmentDecisions] CHECK CONSTRAINT [FK_AssignmentDecisions_Users_ManagerId]
GO
ALTER TABLE [dbo].[EmployeeAvailabilities]  WITH CHECK ADD  CONSTRAINT [FK_EmployeeAvailabilities_Employees_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[EmployeeAvailabilities] CHECK CONSTRAINT [FK_EmployeeAvailabilities_Employees_EmployeeId]
GO
ALTER TABLE [dbo].[EmployeeSkills]  WITH CHECK ADD  CONSTRAINT [FK_EmployeeSkills_Employees_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[EmployeeSkills] CHECK CONSTRAINT [FK_EmployeeSkills_Employees_EmployeeId]
GO
ALTER TABLE [dbo].[EmployeeSkills]  WITH CHECK ADD  CONSTRAINT [FK_EmployeeSkills_Skills_SkillId] FOREIGN KEY([SkillId])
REFERENCES [dbo].[Skills] ([Id])
GO
ALTER TABLE [dbo].[EmployeeSkills] CHECK CONSTRAINT [FK_EmployeeSkills_Skills_SkillId]
GO
ALTER TABLE [dbo].[PasswordResetTokens]  WITH CHECK ADD  CONSTRAINT [FK_PasswordResetTokens_Users_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PasswordResetTokens] CHECK CONSTRAINT [FK_PasswordResetTokens_Users_UserId]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [FK_ProjectAssignments_Employees_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [FK_ProjectAssignments_Employees_EmployeeId]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [FK_ProjectAssignments_ProjectRequirements_ProjectRequirementId] FOREIGN KEY([ProjectRequirementId])
REFERENCES [dbo].[ProjectRequirements] ([Id])
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [FK_ProjectAssignments_ProjectRequirements_ProjectRequirementId]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [FK_ProjectAssignments_Projects_ProjectId] FOREIGN KEY([ProjectId])
REFERENCES [dbo].[Projects] ([Id])
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [FK_ProjectAssignments_Projects_ProjectId]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [FK_ProjectAssignments_TeamRecommendations_TeamRecommendationId] FOREIGN KEY([TeamRecommendationId])
REFERENCES [dbo].[TeamRecommendations] ([Id])
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [FK_ProjectAssignments_TeamRecommendations_TeamRecommendationId]
GO
ALTER TABLE [dbo].[ProjectRequirements]  WITH CHECK ADD  CONSTRAINT [FK_ProjectRequirements_Projects_ProjectId] FOREIGN KEY([ProjectId])
REFERENCES [dbo].[Projects] ([Id])
GO
ALTER TABLE [dbo].[ProjectRequirements] CHECK CONSTRAINT [FK_ProjectRequirements_Projects_ProjectId]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [FK_RecommendationMembers_Employees_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [FK_RecommendationMembers_Employees_EmployeeId]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [FK_RecommendationMembers_ProjectRequirements_ProjectRequirementId] FOREIGN KEY([ProjectRequirementId])
REFERENCES [dbo].[ProjectRequirements] ([Id])
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [FK_RecommendationMembers_ProjectRequirements_ProjectRequirementId]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [FK_RecommendationMembers_TeamRecommendations_TeamRecommendationId] FOREIGN KEY([TeamRecommendationId])
REFERENCES [dbo].[TeamRecommendations] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [FK_RecommendationMembers_TeamRecommendations_TeamRecommendationId]
GO
ALTER TABLE [dbo].[RecommendationRuns]  WITH CHECK ADD  CONSTRAINT [FK_RecommendationRuns_Projects_ProjectId] FOREIGN KEY([ProjectId])
REFERENCES [dbo].[Projects] ([Id])
GO
ALTER TABLE [dbo].[RecommendationRuns] CHECK CONSTRAINT [FK_RecommendationRuns_Projects_ProjectId]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [FK_RefreshTokens_Users_UserId]
GO
ALTER TABLE [dbo].[RequirementSkills]  WITH CHECK ADD  CONSTRAINT [FK_RequirementSkills_ProjectRequirements_ProjectRequirementId] FOREIGN KEY([ProjectRequirementId])
REFERENCES [dbo].[ProjectRequirements] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RequirementSkills] CHECK CONSTRAINT [FK_RequirementSkills_ProjectRequirements_ProjectRequirementId]
GO
ALTER TABLE [dbo].[RequirementSkills]  WITH CHECK ADD  CONSTRAINT [FK_RequirementSkills_Skills_SkillId] FOREIGN KEY([SkillId])
REFERENCES [dbo].[Skills] ([Id])
GO
ALTER TABLE [dbo].[RequirementSkills] CHECK CONSTRAINT [FK_RequirementSkills_Skills_SkillId]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [FK_TeamRecommendations_RecommendationRuns_RecommendationRunId] FOREIGN KEY([RecommendationRunId])
REFERENCES [dbo].[RecommendationRuns] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [FK_TeamRecommendations_RecommendationRuns_RecommendationRunId]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [FK_TeamRecommendations_TeamRecommendations_ParentRecommendationId] FOREIGN KEY([ParentRecommendationId])
REFERENCES [dbo].[TeamRecommendations] ([Id])
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [FK_TeamRecommendations_TeamRecommendations_ParentRecommendationId]
GO
ALTER TABLE [dbo].[AssignmentDecisions]  WITH CHECK ADD  CONSTRAINT [CK_AssignmentDecisions_Decision] CHECK  (([Decision]=N'Modified' OR [Decision]=N'Rejected' OR [Decision]=N'Approved'))
GO
ALTER TABLE [dbo].[AssignmentDecisions] CHECK CONSTRAINT [CK_AssignmentDecisions_Decision]
GO
ALTER TABLE [dbo].[EmployeeAvailabilities]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeAvailabilities_DateRange] CHECK  (([StartDate]<=[EndDate]))
GO
ALTER TABLE [dbo].[EmployeeAvailabilities] CHECK CONSTRAINT [CK_EmployeeAvailabilities_DateRange]
GO
ALTER TABLE [dbo].[EmployeeAvailabilities]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeAvailabilities_UnavailableHoursPerWeek] CHECK  (([UnavailableHoursPerWeek]>(0) AND [UnavailableHoursPerWeek]<=(168)))
GO
ALTER TABLE [dbo].[EmployeeAvailabilities] CHECK CONSTRAINT [CK_EmployeeAvailabilities_UnavailableHoursPerWeek]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [CK_Employees_Status] CHECK  (([Status]=N'Inactive' OR [Status]=N'Active'))
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [CK_Employees_Status]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [CK_Employees_WeeklyCapacityHours] CHECK  (([WeeklyCapacityHours]>(0) AND [WeeklyCapacityHours]<=(168)))
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [CK_Employees_WeeklyCapacityHours]
GO
ALTER TABLE [dbo].[EmployeeSkills]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeSkills_ProficiencyLevel] CHECK  (([ProficiencyLevel]>=(1) AND [ProficiencyLevel]<=(5)))
GO
ALTER TABLE [dbo].[EmployeeSkills] CHECK CONSTRAINT [CK_EmployeeSkills_ProficiencyLevel]
GO
ALTER TABLE [dbo].[EmployeeSkills]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeSkills_YearsOfExperience] CHECK  (([YearsOfExperience]>=(0)))
GO
ALTER TABLE [dbo].[EmployeeSkills] CHECK CONSTRAINT [CK_EmployeeSkills_YearsOfExperience]
GO
ALTER TABLE [dbo].[PasswordResetTokens]  WITH CHECK ADD  CONSTRAINT [CK_PasswordResetTokens_ExpiresAt] CHECK  (([ExpiresAt]>[CreatedAt]))
GO
ALTER TABLE [dbo].[PasswordResetTokens] CHECK CONSTRAINT [CK_PasswordResetTokens_ExpiresAt]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [CK_ProjectAssignments_AllocatedHoursPerWeek] CHECK  (([AllocatedHoursPerWeek]>(0)))
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [CK_ProjectAssignments_AllocatedHoursPerWeek]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [CK_ProjectAssignments_DateRange] CHECK  (([StartDate]<=[EndDate]))
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [CK_ProjectAssignments_DateRange]
GO
ALTER TABLE [dbo].[ProjectAssignments]  WITH CHECK ADD  CONSTRAINT [CK_ProjectAssignments_Status] CHECK  (([Status]=N'Cancelled' OR [Status]=N'Confirmed' OR [Status]=N'Proposed'))
GO
ALTER TABLE [dbo].[ProjectAssignments] CHECK CONSTRAINT [CK_ProjectAssignments_Status]
GO
ALTER TABLE [dbo].[ProjectRequirements]  WITH CHECK ADD  CONSTRAINT [CK_ProjectRequirements_MinExperienceYears] CHECK  (([MinExperienceYears]>=(0)))
GO
ALTER TABLE [dbo].[ProjectRequirements] CHECK CONSTRAINT [CK_ProjectRequirements_MinExperienceYears]
GO
ALTER TABLE [dbo].[ProjectRequirements]  WITH CHECK ADD  CONSTRAINT [CK_ProjectRequirements_RequiredHeadcount] CHECK  (([RequiredHeadcount]>(0)))
GO
ALTER TABLE [dbo].[ProjectRequirements] CHECK CONSTRAINT [CK_ProjectRequirements_RequiredHeadcount]
GO
ALTER TABLE [dbo].[ProjectRequirements]  WITH CHECK ADD  CONSTRAINT [CK_ProjectRequirements_RequiredHoursPerWeek] CHECK  (([RequiredHoursPerWeek]>(0)))
GO
ALTER TABLE [dbo].[ProjectRequirements] CHECK CONSTRAINT [CK_ProjectRequirements_RequiredHoursPerWeek]
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [CK_Projects_DateRange] CHECK  (([StartDate]<=[EndDate]))
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [CK_Projects_DateRange]
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [CK_Projects_EstimatedEffort] CHECK  (([EstimatedEffort] IS NULL OR [EstimatedEffort]>(0)))
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [CK_Projects_EstimatedEffort]
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [CK_Projects_Priority] CHECK  (([Priority]=N'High' OR [Priority]=N'Medium' OR [Priority]=N'Low'))
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [CK_Projects_Priority]
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [CK_Projects_Status] CHECK  (([Status]=N'Cancelled' OR [Status]=N'Completed' OR [Status]=N'Active' OR [Status]=N'Planning' OR [Status]=N'Draft'))
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [CK_Projects_Status]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_AllocatedHoursPerWeek] CHECK  (([AllocatedHoursPerWeek]>(0)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_AllocatedHoursPerWeek]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_AvailabilityScore] CHECK  (([AvailabilityScore]>=(0) AND [AvailabilityScore]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_AvailabilityScore]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_DeadlineScore] CHECK  (([DeadlineScore]>=(0) AND [DeadlineScore]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_DeadlineScore]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_ExperienceScore] CHECK  (([ExperienceScore]>=(0) AND [ExperienceScore]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_ExperienceScore]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_IndividualScore] CHECK  (([IndividualScore]>=(0) AND [IndividualScore]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_IndividualScore]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_PeakUtilization] CHECK  (([PeakUtilization]>=(0) AND [PeakUtilization]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_PeakUtilization]
GO
ALTER TABLE [dbo].[RecommendationMembers]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationMembers_SkillScore] CHECK  (([SkillScore]>=(0) AND [SkillScore]<=(100)))
GO
ALTER TABLE [dbo].[RecommendationMembers] CHECK CONSTRAINT [CK_RecommendationMembers_SkillScore]
GO
ALTER TABLE [dbo].[RecommendationRuns]  WITH CHECK ADD  CONSTRAINT [CK_RecommendationRuns_Status] CHECK  (([Status]=N'Failed' OR [Status]=N'Completed'))
GO
ALTER TABLE [dbo].[RecommendationRuns] CHECK CONSTRAINT [CK_RecommendationRuns_Status]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [CK_RefreshTokens_ExpiresAt] CHECK  (([ExpiresAt]>[CreatedAt]))
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [CK_RefreshTokens_ExpiresAt]
GO
ALTER TABLE [dbo].[RequirementSkills]  WITH CHECK ADD  CONSTRAINT [CK_RequirementSkills_RequiredLevel] CHECK  (([RequiredLevel]>=(1) AND [RequiredLevel]<=(5)))
GO
ALTER TABLE [dbo].[RequirementSkills] CHECK CONSTRAINT [CK_RequirementSkills_RequiredLevel]
GO
ALTER TABLE [dbo].[RequirementSkills]  WITH CHECK ADD  CONSTRAINT [CK_RequirementSkills_Weight] CHECK  (([Weight]>(0) AND [Weight]<=(100)))
GO
ALTER TABLE [dbo].[RequirementSkills] CHECK CONSTRAINT [CK_RequirementSkills_Weight]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [CK_TeamRecommendations_AverageIndividualScore] CHECK  (([AverageIndividualScore]>=(0) AND [AverageIndividualScore]<=(100)))
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [CK_TeamRecommendations_AverageIndividualScore]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [CK_TeamRecommendations_Rank] CHECK  (([Rank]>(0)))
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [CK_TeamRecommendations_Rank]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [CK_TeamRecommendations_Status] CHECK  (([Status]=N'Modified' OR [Status]=N'Rejected' OR [Status]=N'Approved' OR [Status]=N'Suggested'))
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [CK_TeamRecommendations_Status]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [CK_TeamRecommendations_TotalScore] CHECK  (([TotalScore]>=(0) AND [TotalScore]<=(100)))
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [CK_TeamRecommendations_TotalScore]
GO
ALTER TABLE [dbo].[TeamRecommendations]  WITH CHECK ADD  CONSTRAINT [CK_TeamRecommendations_WorkloadBalanceScore] CHECK  (([WorkloadBalanceScore]>=(0) AND [WorkloadBalanceScore]<=(100)))
GO
ALTER TABLE [dbo].[TeamRecommendations] CHECK CONSTRAINT [CK_TeamRecommendations_WorkloadBalanceScore]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [CK_Users_FailedLoginCount] CHECK  (([FailedLoginCount]>=(0)))
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [CK_Users_FailedLoginCount]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [CK_Users_Role] CHECK  (([Role]=N'Admin' OR [Role]=N'Manager'))
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [CK_Users_Role]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [CK_Users_Status] CHECK  (([Status]=N'Inactive' OR [Status]=N'Active'))
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [CK_Users_Status]
GO
