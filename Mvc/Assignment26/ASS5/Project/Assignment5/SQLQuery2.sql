-- 1. مسح كل الداتا القديمة عشان نبدأ نضافة
-- (لازم بالترتيب ده عشان الـ Foreign Keys)
DELETE FROM StuCrsRes;
DELETE FROM Students;
DELETE FROM Teachers;
DELETE FROM Courses;
DELETE FROM Departments;

-- 2. تصفير الـ ID (عشان يبدأ يعد من 1)
DBCC CHECKIDENT ('dbo.StuCrsRes', RESEED, 0);
DBCC CHECKIDENT ('dbo.Students', RESEED, 0);
DBCC CHECKIDENT ('dbo.Teachers', RESEED, 0);
DBCC CHECKIDENT ('dbo.Courses', RESEED, 0);
DBCC CHECKIDENT ('dbo.Departments', RESEED, 0);
GO

-- 3. إضافة الأقسام
-- (قسم كبير "Main" وقسم صغير "Branch")
INSERT INTO Departments (Name, MgrName) VALUES 
('Computer Science', 'Dr. Ahmed Ali'),  -- ID = 1
('Business', 'Prof. Mona Said');     -- ID = 2
GO

-- 4. إضافة كورسات
INSERT INTO Courses (Name, MinDegree, DepartmentId) VALUES
('Programming 101', 50, 1), -- ID = 1 (تبع CS)
('Databases', 60, 1),       -- ID = 2 (تبع CS)
('Marketing', 55, 2);       -- ID = 3 (تبع Business)
GO

-- 5. إضافة طلبة
-- (هنضيف 51 طالب في CS عشان نختبر حالة "Main")
-- (26 منهم أكبر من 25 سنة)
DECLARE @i INT = 1;
WHILE @i <= 25
BEGIN
    INSERT INTO Students (Name, Age, DepartmentId) VALUES 
    ('CS Student (Old) ' + CAST(@i AS VARCHAR), 26, 1);
    SET @i = @i + 1;
END

SET @i = 1;
WHILE @i <= 26
BEGIN
    INSERT INTO Students (Name, Age, DepartmentId) VALUES 
    ('CS Student (Young) ' + CAST(@i AS VARCHAR), 22, 1);
    SET @i = @i + 1;
END
GO
-- (عدد طلبة CS الإجمالي = 51 طالب)

-- (هنضيف 10 طلبة في Business عشان نختبر حالة "Branch")
-- (5 منهم أكبر من 25 سنة)
INSERT INTO Students (Name, Age, DepartmentId) VALUES
('Business Student (Old) 1', 30, 2),
('Business Student (Old) 2', 28, 2),
('Business Student (Old) 3', 27, 2),
('Business Student (Old) 4', 26, 2),
('Business Student (Old) 5', 29, 2),
('Business Student (Young) 1', 21, 2),
('Business Student (Young) 2', 22, 2),
('Business Student (Young) 3', 20, 2),
('Business Student (Young) 4', 21, 2),
('Business Student (Young) 5', 22, 2);
GO
-- (عدد طلبة Business الإجمالي = 10 طلاب)

-- 6. تسجيل الطلبة في كورسات (اختياري بس مهم)
INSERT INTO StuCrsRes (StudentId, CourseId, State) VALUES
(1, 1, 80),  -- CS Student 1 في كورس Programming 101
(1, 2, 75),  -- CS Student 1 في كورس Databases
(52, 3, 90); -- Business Student 1 في كورس Marketing
GO

SELECT 'Test Data Added Successfully!' AS Result;