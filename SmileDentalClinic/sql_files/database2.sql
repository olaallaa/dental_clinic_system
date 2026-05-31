USE SmileDentalClinic;
GO

-- ============================================
-- 1. USERS
-- ============================================
INSERT INTO [USER] (Username, PasswordHash, FullName, Role, Email, Phone) VALUES
('admin', 'admin123', 'System Administrator', 'Admin', 'admin@smiledental.com', '01000000000'),
('dr.ahmed', 'doctor123', 'Dr. Ahmed Hassan', 'Doctor', 'ahmed@smiledental.com', '01001234567'),
('dr.mona', 'doctor123', 'Dr. Mona Youssef', 'Doctor', 'mona@smiledental.com', '01007654321'),
('dr.karim', 'doctor123', 'Dr. Karim Ali', 'Doctor', 'karim@smiledental.com', '01005555555'),
('reception', 'reception123', 'Sara Mohamed', 'Receptionist', 'reception@smiledental.com', '01001112233');
GO

-- ============================================
-- 2. PATIENTS
-- ============================================
INSERT INTO PATIENT (PatientNumber, Name, Phone, DateOfBirth, Address, Gender) VALUES
('P001', 'Ahmed Mohamed', '01234567890', '1994-05-15', '123 Tahrir Street, Cairo', 'Male'),
('P002', 'Sara Hassan', '01122334455', '1999-08-22', '45 Nile Street, Giza', 'Female'),
('P003', 'Omar Khaled', '01099887766', '1979-03-10', '78 Corniche Road, Alexandria', 'Male'),
('P004', 'Layla Mahmoud', '01266554433', '1988-11-30', '12 Pyramids Avenue, Giza', 'Female'),
('P005', 'Youssef Adel', '01111222333', '2005-07-05', '56 Heliopolis, Cairo', 'Male'),
('P006', 'Nour Ibrahim', '01012345678', '1996-02-14', '90 Mohandessin, Cairo', 'Female'),
('P007', 'Khaled Samir', '01559876543', '1982-09-25', '23 Maadi, Cairo', 'Male'),
('P008', 'Mariam Fathy', '01098761234', '2000-12-01', '67 Zamalek, Cairo', 'Female'),
('P009', 'Hassan Ali', '01155667788', '1970-06-18', '34 Dokki, Giza', 'Male'),
('P010', 'Fatma Reda', '01233445566', '1998-04-30', '89 Nasr City, Cairo', 'Female');
GO

-- ============================================
-- 3. DOCTORS
-- ============================================
INSERT INTO DOCTOR (DoctorNumber, Name, Specialization, Phone) VALUES
('D001', 'Ahmed Hassan', 'General Dentistry', '01001234567'),
('D002', 'Mona Youssef', 'Orthodontics', '01007654321'),
('D003', 'Karim Ali', 'Oral Surgery', '01005555555'),
('D004', 'Nada Mahmoud', 'Pediatric Dentistry', '01003334455'),
('D005', 'Tamer Salah', 'Periodontics', '01002221111');
GO

-- ============================================
-- 4. DOCTOR SCHEDULES
-- ============================================
INSERT INTO DOCTOR_SCHEDULE (DoctorID, DayOfWeek, StartTime, EndTime) VALUES
(1, 'Saturday', '10:00', '18:00'),
(1, 'Sunday', '10:00', '18:00'),
(1, 'Monday', '10:00', '18:00'),
(1, 'Tuesday', '10:00', '18:00'),
(1, 'Wednesday', '10:00', '18:00'),

(2, 'Saturday', '09:00', '17:00'),
(2, 'Sunday', '09:00', '17:00'),
(2, 'Monday', '09:00', '17:00'),
(2, 'Tuesday', '09:00', '17:00'),

(3, 'Sunday', '11:00', '19:00'),
(3, 'Monday', '11:00', '19:00'),
(3, 'Tuesday', '11:00', '19:00'),
(3, 'Wednesday', '11:00', '19:00'),
(3, 'Thursday', '11:00', '19:00'),

(4, 'Saturday', '08:00', '14:00'),
(4, 'Sunday', '08:00', '14:00'),
(4, 'Monday', '08:00', '14:00'),
(4, 'Tuesday', '08:00', '14:00'),
(4, 'Wednesday', '08:00', '14:00'),
(4, 'Thursday', '08:00', '14:00'),

(5, 'Monday', '13:00', '21:00'),
(5, 'Tuesday', '13:00', '21:00'),
(5, 'Wednesday', '13:00', '21:00'),
(5, 'Thursday', '13:00', '21:00');
GO

-- ============================================
-- 5. TREATMENT TYPES
-- ============================================
INSERT INTO TREATMENT_TYPE (TreatmentCode, TreatmentName, DefaultCost) VALUES
('T001', 'Teeth Cleaning', 300.00),
('T002', 'Tooth Filling', 500.00),
('T003', 'Tooth Extraction', 400.00),
('T004', 'Root Canal', 1500.00),
('T005', 'Dental Crown', 2000.00),
('T006', 'Orthodontics (Braces)', 5000.00),
('T007', 'Clear Aligners', 8000.00),
('T008', 'Dental Implant', 10000.00),
('T009', 'X-Ray', 150.00),
('T010', 'Comprehensive Examination', 200.00),
('T011', 'Wisdom Tooth Extraction', 2500.00),
('T012', 'Teeth Whitening', 1200.00);
GO

-- ============================================
-- 6. APPOINTMENTS (Only 3 valid statuses)
-- ============================================

-- TODAY
INSERT INTO APPOINTMENT (AppointmentDate, AppointmentTime, Duration, Status, PatientID, DoctorID) VALUES
(CAST(GETDATE() AS DATE), '10:00', 30, 'Scheduled', 1, 1),
(CAST(GETDATE() AS DATE), '11:00', 45, 'Scheduled', 3, 1),
(CAST(GETDATE() AS DATE), '12:00', 30, 'Scheduled', 4, 4),
(CAST(GETDATE() AS DATE), '14:00', 60, 'Scheduled', 5, 3);

-- TOMORROW
INSERT INTO APPOINTMENT (AppointmentDate, AppointmentTime, Duration, Status, PatientID, DoctorID) VALUES
(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE), '09:00', 30, 'Scheduled', 6, 2),
(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE), '10:00', 45, 'Scheduled', 7, 1),
(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE), '15:00', 60, 'Scheduled', 9, 3);

-- PAST (Completed & Cancelled)
INSERT INTO APPOINTMENT (AppointmentDate, AppointmentTime, Duration, Status, PatientID, DoctorID) VALUES
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), '10:00', 30, 'Completed', 1, 1),
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), '11:00', 30, 'Completed', 2, 2),
(DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), '14:00', 45, 'Completed', 3, 3),
(DATEADD(DAY, -3, CAST(GETDATE() AS DATE)), '09:00', 30, 'Cancelled', 4, 1),
(DATEADD(DAY, -3, CAST(GETDATE() AS DATE)), '10:00', 30, 'Cancelled', 8, 5),
(DATEADD(DAY, -4, CAST(GETDATE() AS DATE)), '15:00', 60, 'Cancelled', 5, 2);
GO

-- ============================================
-- 7. VISITS
-- ============================================
INSERT INTO VISIT (VisitDate, Diagnosis, TreatmentNotes, DoctorNotes, TotalCost, PaymentStatus, PatientID, DoctorID, AppointmentID) VALUES
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Tooth decay in molar #19', 'Composite filling applied', 'Patient tolerated well', 500.00, 'Paid', 1, 1, 8),
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Gum inflammation', 'Scaling performed', 'Follow-up in 3 months', 300.00, 'Paid', 2, 2, 9),
(DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), 'Impacted wisdom tooth #32', 'Surgical extraction', 'Prescribed antibiotics', 2500.00, 'Paid', 3, 3, 10),
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Deep cavity in tooth #3', 'Root canal started', 'Return in 2 weeks', 1650.00, 'Pending', 1, 1, NULL),
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Routine checkup', 'No issues found', 'Good oral hygiene', 200.00, 'Pending', 6, 4, NULL),
(DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 'Crooked teeth', 'Braces recommended', 'Patient will decide', 200.00, 'Pending', 7, 2, NULL);
GO

-- ============================================
-- 8. VISIT TREATMENTS
-- ============================================
INSERT INTO VISIT_TREATMENT (VisitID, TreatmentID, Quantity, Cost, Notes) VALUES
(1, 2, 1, 500.00, 'Composite filling #19'),
(2, 1, 1, 300.00, 'Full mouth scaling'),
(2, 10, 1, 0.00, 'Exam included'),
(3, 11, 1, 2500.00, 'Surgical extraction #32'),
(3, 9, 1, 0.00, 'X-Ray included'),
(4, 4, 1, 1500.00, 'Root canal #3'),
(4, 9, 1, 150.00, 'Periapical X-Ray'),
(5, 10, 1, 200.00, 'Routine checkup'),
(6, 10, 1, 200.00, 'Ortho consultation');
GO

-- ============================================
-- 9. UPDATE VISIT TOTALS
-- ============================================
UPDATE VISIT SET TotalCost = (SELECT ISNULL(SUM(Cost), 0) FROM VISIT_TREATMENT WHERE VISIT_TREATMENT.VisitID = VISIT.VisitID);
GO

-- ============================================
-- VERIFICATION
-- ============================================
PRINT '=========================================';
PRINT 'TEST DATA INSERTED SUCCESSFULLY!';
PRINT '=========================================';
PRINT '';
PRINT 'COUNTS:';
SELECT 'Users' AS [Table], COUNT(*) AS [Count] FROM [USER]
UNION ALL SELECT 'Patients', COUNT(*) FROM PATIENT
UNION ALL SELECT 'Doctors', COUNT(*) FROM DOCTOR
UNION ALL SELECT 'Schedules', COUNT(*) FROM DOCTOR_SCHEDULE
UNION ALL SELECT 'Treatments', COUNT(*) FROM TREATMENT_TYPE
UNION ALL SELECT 'Appointments', COUNT(*) FROM APPOINTMENT
UNION ALL SELECT 'Visits', COUNT(*) FROM VISIT
UNION ALL SELECT 'Visit Treatments', COUNT(*) FROM VISIT_TREATMENT;
PRINT '';
PRINT 'LOGIN CREDENTIALS:';
PRINT '  Admin     : admin      / admin123';
PRINT '  Doctor    : dr.ahmed   / doctor123';
PRINT '  Reception : reception  / reception123';
PRINT '';
PRINT 'NOTE: Invoices will be generated from the application.';
PRINT '=========================================';
GO