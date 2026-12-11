-- 1️⃣ Create the EmployeeAttendance table
CREATE TABLE EmployeeAttendance
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeName NVARCHAR(100) NOT NULL,
    CheckInTime NVARCHAR(20) NOT NULL,
    CheckOutTime NVARCHAR(20) NOT NULL,
    TotalHours NVARCHAR(10) NOT NULL,
    Attended NVARCHAR(5) NOT NULL  -- "Yes" or "No"
);

-- 2️⃣ Insert 5 initial rows
INSERT INTO EmployeeAttendance (EmployeeName, CheckInTime, CheckOutTime, TotalHours, Attended)
VALUES 
('Gopika', '09:00 AM', '06:00 PM', '8', 'Yes'),
('Felina', '09:15 AM', '06:15 PM', '8', 'Yes'),
('Aparna', '10:00 AM', '07:00 PM', '8', 'Yes'),
('Alice', '10:00 AM', '06:00 PM', '7', 'No'),
('Manoj', 'Absent', 'Absent', '0', 'No');

-- 3️⃣ Optional: Insert a new row
INSERT INTO EmployeeAttendance (EmployeeName, CheckInTime, CheckOutTime, TotalHours, Attended)
VALUES ('Rajesh', '09:30 AM', '06:00 PM', '8', 'Yes');

-- 4️⃣ View all rows
SELECT * FROM EmployeeAttendance;

-- 5️⃣ Optional: Delete a row by Id
-- DELETE FROM EmployeeAttendance WHERE Id = 6;

-- 6️⃣ Optional: Update a record
-- UPDATE EmployeeAttendance
-- SET CheckOutTime = '06:30 PM', TotalHours = '9'
-- WHERE EmployeeName = 'Rajesh';
