-- =========================================
-- 1. CREATE DATABASE
-- =========================================
CREATE DATABASE TaskManagementDb;
GO

USE TaskManagementDb;
GO

-- =========================================
-- 2. USERS TABLE
-- =========================================
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- =========================================
-- 3. TASKS TABLE
-- =========================================
CREATE TABLE Tasks (
    TaskId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Todo',
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,

    CONSTRAINT FK_Tasks_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(UserId)
        ON DELETE CASCADE,

    CONSTRAINT CK_Tasks_Status
        CHECK (Status IN ('Todo', 'In Progress', 'Done'))
);
GO

-- =========================================
-- 4. SAMPLE DATA - USERS
-- =========================================
INSERT INTO Users (UserName, Email)
VALUES
('Abdul Baasith', 'abdul@example.com'),
('Student One', 'student1@example.com'),
('Student Two', 'student2@example.com'),
('Admin User', 'admin@example.com'),
('Test User', 'test@example.com');
GO

-- =========================================
-- 5. SAMPLE DATA - TASKS
-- =========================================
INSERT INTO Tasks (Title, Description, Status, UserId)
VALUES
('Create Database', 'Create Users and Tasks tables', 'Done', 1),
('Build User API', 'Develop User CRUD APIs using ADO.NET', 'In Progress', 1),
('Build Task API', 'Develop Task CRUD APIs with JOIN logic', 'Todo', 1),
('Frontend Design', 'Create HTML/CSS pages for UI', 'Todo', 2),
('Connect API', 'Use Fetch API to connect backend', 'Todo', 2),
('Testing APIs', 'Test all endpoints using Postman', 'In Progress', 3),
('Fix Bugs', 'Resolve validation and runtime issues', 'Todo', 4),
('Final Submission', 'Prepare project for submission', 'Todo', 5);
GO

-- =========================================
-- 6. BASIC SELECT QUERIES
-- =========================================

SELECT * FROM Users;
SELECT * FROM Tasks;

-- =========================================
-- 7. JOIN QUERY (TASK + USER NAME)
-- =========================================
SELECT 
    t.TaskId,
    t.Title,
    t.Description,
    t.Status,
    t.CreatedDate,
    t.UserId,
    u.UserName
FROM Tasks t
INNER JOIN Users u ON t.UserId = u.UserId;
GO

-- =========================================
-- 8. USER WITH TASKS (LEFT JOIN)
-- =========================================
SELECT 
    u.UserId,
    u.UserName,
    u.Email,
    t.TaskId,
    t.Title,
    t.Status,
    t.CreatedDate
FROM Users u
LEFT JOIN Tasks t ON u.UserId = t.UserId
ORDER BY u.UserId;
GO

-- =========================================
-- 9. SEARCH QUERY (USED IN API)
-- =========================================
-- Example: search tasks by title
DECLARE @Search NVARCHAR(100) = 'Build';

SELECT 
    t.TaskId,
    t.Title,
    t.Description,
    t.Status,
    t.CreatedDate,
    u.UserName
FROM Tasks t
INNER JOIN Users u ON t.UserId = u.UserId
WHERE t.Title LIKE '%' + @Search + '%';
GO



SELECT 'Total Tasks' AS Label, COUNT(*) AS Value FROM Tasks
UNION ALL
SELECT 'Todo', COUNT(*) FROM Tasks WHERE Status = 'Todo'
UNION ALL
SELECT 'In Progress', COUNT(*) FROM Tasks WHERE Status = 'In Progress'
UNION ALL
SELECT 'Done', COUNT(*) FROM Tasks WHERE Status = 'Done';
GO