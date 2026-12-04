-- Practice queries for SchoolAdoDb (joins and subqueries) -- run after some data exists
USE SchoolAdoDb;
GO

-- 1. INNER JOIN: each course with the teacher who created it
SELECT c.CourseId, c.Title, c.Credits, u.Name AS Teacher
FROM dbo.Courses c
INNER JOIN dbo.Users u ON u.UserId = c.CreatedBy;

-- 2. LEFT JOIN: all courses, including those with no creator (seed data)
SELECT c.Title, ISNULL(u.Name, '(none)') AS Teacher
FROM dbo.Courses c
LEFT JOIN dbo.Users u ON u.UserId = c.CreatedBy;

-- 3. GROUP BY + JOIN: number of courses created per teacher
SELECT u.Name, COUNT(c.CourseId) AS CourseCount
FROM dbo.Users u
LEFT JOIN dbo.Courses c ON c.CreatedBy = u.UserId
WHERE u.Designation = 'Teacher'
GROUP BY u.Name;

-- 4. Subquery: courses with more credits than the average
SELECT Title, Credits
FROM dbo.Courses
WHERE Credits > (SELECT AVG(CAST(Credits AS FLOAT)) FROM dbo.Courses);

-- 5. Subquery with IN: teachers who have created at least one course
SELECT Name, Email
FROM dbo.Users
WHERE UserId IN (SELECT DISTINCT CreatedBy FROM dbo.Courses WHERE CreatedBy IS NOT NULL);

-- 6. Proof that passwords are hashed (BCrypt hashes start with $2)
SELECT Email, LEFT(PasswordHash, 7) AS HashStart FROM dbo.Users;
GO
