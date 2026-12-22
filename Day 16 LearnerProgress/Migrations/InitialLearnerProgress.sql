CREATE TABLE [dbo].[Courses]
(
	[CourseId] int IDENTITY(1,1) NOT NULL,
	[Title] nvarchar(160) NOT NULL,
	[Description] nvarchar(1000) NULL,
	CONSTRAINT [PK_Courses] PRIMARY KEY ([CourseId])
);
GO

CREATE TABLE [dbo].[Learners]
(
	[LearnerId] int IDENTITY(1,1) NOT NULL,
	[FullName] nvarchar(120) NOT NULL,
	[Email] nvarchar(256) NOT NULL,
	[CreatedUtc] datetime2 NOT NULL,
	CONSTRAINT [PK_Learners] PRIMARY KEY ([LearnerId])
);
GO

CREATE TABLE [dbo].[Enrollments]
(
	[EnrollmentId] int IDENTITY(1,1) NOT NULL,
	[LearnerId] int NOT NULL,
	[CourseId] int NOT NULL,
	[EnrolledUtc] datetime2 NOT NULL,
	[ProgressPercentage] decimal(5,2) NOT NULL,
	CONSTRAINT [PK_Enrollments] PRIMARY KEY ([EnrollmentId]),
	CONSTRAINT [FK_Enrollments_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses] ([CourseId]) ON DELETE NO ACTION,
	CONSTRAINT [FK_Enrollments_Learners_LearnerId] FOREIGN KEY ([LearnerId]) REFERENCES [dbo].[Learners] ([LearnerId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Learners_Email] ON [dbo].[Learners] ([Email]);
CREATE INDEX [IX_Enrollments_CourseId] ON [dbo].[Enrollments] ([CourseId]);
CREATE UNIQUE INDEX [IX_Enrollments_LearnerId_CourseId] ON [dbo].[Enrollments] ([LearnerId], [CourseId]);
GO

-- EF Core records applied migrations in dbo.__EFMigrationsHistory.
