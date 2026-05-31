-- ============================================
-- SMILE DENTAL CLINIC DATABASE
-- Complete Creation Script
-- ============================================

USE master;
GO

-- حذف قاعدة البيانات لو موجود

-- إنشاء قاعدة البيانات
CREATE DATABASE SmileDentalClinic;
GO

USE SmileDentalClinic;
GO

-- ============================================
-- 1. PATIENT Table
-- ============================================
CREATE TABLE PATIENT (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    PatientNumber NVARCHAR(20) UNIQUE NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Age INT,
    Address NVARCHAR(200),
    Gender NVARCHAR(10),
    RegistrationDate DATE DEFAULT CAST(GETDATE() AS DATE),
    IsActive BIT DEFAULT 1
);
GO

-- ============================================
-- 2. DOCTOR Table
-- ============================================
CREATE TABLE DOCTOR (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    DoctorNumber NVARCHAR(20) UNIQUE NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Specialization NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20),
    WorkDays NVARCHAR(100),
    IsActive BIT DEFAULT 1
);
GO

-- ============================================
-- 3. TREATMENT_TYPE Table
-- ============================================
CREATE TABLE TREATMENT_TYPE (
    TreatmentID INT IDENTITY(1,1) PRIMARY KEY,
    TreatmentName NVARCHAR(50) NOT NULL,
    DefaultCost DECIMAL(10,2) NOT NULL
);
GO

-- ============================================
-- 4. APPOINTMENT Table
-- ============================================
CREATE TABLE APPOINTMENT (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Duration INT DEFAULT 30,
    Status NVARCHAR(20) DEFAULT 'Scheduled',
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    FOREIGN KEY (PatientID) REFERENCES PATIENT(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES DOCTOR(DoctorID)
);
GO

-- ============================================
-- 5. VISIT Table
-- ============================================
CREATE TABLE VISIT (
    VisitID INT IDENTITY(1,1) PRIMARY KEY,
    VisitDate DATE NOT NULL,
    Diagnosis NVARCHAR(500),
    TreatmentNotes NVARCHAR(500),
    DoctorNotes NVARCHAR(500),
    Cost DECIMAL(10,2),
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    TreatmentID INT,
    AppointmentID INT,
    FOREIGN KEY (PatientID) REFERENCES PATIENT(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES DOCTOR(DoctorID),
    FOREIGN KEY (TreatmentID) REFERENCES TREATMENT_TYPE(TreatmentID),
    FOREIGN KEY (AppointmentID) REFERENCES APPOINTMENT(AppointmentID)
);
GO

-- ============================================
-- 6. INVOICE Table
-- ============================================
CREATE TABLE INVOICE (
    InvoiceID INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(20) UNIQUE NOT NULL,
    InvoiceDate DATE DEFAULT CAST(GETDATE() AS DATE),
    PaymentDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(20) DEFAULT 'Cash',
    VisitID INT NOT NULL,
    FOREIGN KEY (VisitID) REFERENCES VISIT(VisitID)
);
GO

-- ============================================
-- INDEXES
-- ============================================
CREATE INDEX IX_APPOINTMENT_Date ON APPOINTMENT(AppointmentDate);
CREATE INDEX IX_APPOINTMENT_PatientID ON APPOINTMENT(PatientID);
CREATE INDEX IX_APPOINTMENT_DoctorID ON APPOINTMENT(DoctorID);
CREATE INDEX IX_VISIT_PatientID ON VISIT(PatientID);
CREATE INDEX IX_VISIT_DoctorID ON VISIT(DoctorID);
CREATE INDEX IX_VISIT_TreatmentID ON VISIT(TreatmentID);
CREATE INDEX IX_INVOICE_VisitID ON INVOICE(VisitID);
CREATE INDEX IX_INVOICE_InvoiceDate ON INVOICE(InvoiceDate);
GO

-- ============================================
-- CHECK CONSTRAINTS
-- ============================================
ALTER TABLE PATIENT ADD CONSTRAINT CHK_Patient_Age CHECK (Age >= 0 AND Age <= 120);
ALTER TABLE VISIT ADD CONSTRAINT CHK_Visit_Cost CHECK (Cost >= 0);
ALTER TABLE INVOICE ADD CONSTRAINT CHK_Invoice_Amount CHECK (Amount >= 0);
ALTER TABLE TREATMENT_TYPE ADD CONSTRAINT CHK_Treatment_DefaultCost CHECK (DefaultCost >= 0);
ALTER TABLE APPOINTMENT ADD CONSTRAINT CHK_Appointment_Status 
    CHECK (Status IN ('Scheduled', 'Completed', 'Cancelled'));
ALTER TABLE INVOICE ADD CONSTRAINT CHK_Invoice_PaymentMethod 
    CHECK (PaymentMethod IN ('Cash', 'Credit Card', 'Debit Card', 'Insurance'));
GO

-- ============================================
-- SAMPLE DATA
-- ============================================

INSERT INTO TREATMENT_TYPE (TreatmentName, DefaultCost) VALUES
('Tooth Filling', 500.00),
('Teeth Cleaning', 300.00),
('Tooth Extraction', 400.00),
('Root Canal', 1500.00),
('Orthodontics (Braces)', 5000.00);
GO

INSERT INTO DOCTOR (DoctorNumber, Name, Specialization, Phone, WorkDays) VALUES
('D001', 'Dr. Ahmed Hassan', 'Treatment', '01001234567', 'Saturday,Sunday,Monday,Tuesday,Wednesday'),
('D002', 'Dr. Mona Youssef', 'Orthodontics', '01007654321', 'Saturday,Sunday,Monday,Tuesday'),
('D003', 'Dr. Karim Ali', 'Cleaning', '01005555555', 'Saturday,Sunday,Monday,Wednesday,Thursday');
GO

INSERT INTO PATIENT (PatientNumber, Name, Phone, Age, Address, Gender) VALUES
('P001', 'Ahmed Mohamed', '01234567890', 30, 'Cairo, Egypt', 'Male'),
('P002', 'Sara Hassan', '01122334455', 25, 'Giza, Egypt', 'Female'),
('P003', 'Omar Khaled', '01099887766', 45, 'Alexandria, Egypt', 'Male');
-- ============================================
INSERT INTO APPOINTMENT (AppointmentDate, AppointmentTime, Duration, Status, PatientID, DoctorID)
VALUES 
('2026-04-13', '10:00:00', 30, 'Scheduled', 1, 1),
('2026-04-13', '11:00:00', 30, 'Scheduled', 2, 2),
('2026-04-13', '14:00:00', 45, 'Completed', 3, 1),
('2026-04-14', '09:00:00', 30, 'Scheduled', 1, 3),
('2026-04-14', '15:00:00', 60, 'Cancelled', 2, 1);
GO

-- إضافة زيارات تجريبية
INSERT INTO VISIT (VisitDate, Diagnosis, TreatmentNotes, DoctorNotes, Cost, PatientID, DoctorID, TreatmentID, AppointmentID)
VALUES 
('2026-04-13', 'Tooth decay in molar', 'Filling applied', 'Patient cooperative', 500.00, 1, 1, 1, 1),
('2026-04-13', 'Gum inflammation', 'Deep cleaning performed', 'Schedule follow-up', 300.00, 2, 2, 2, 2),
('2026-04-12', 'Wisdom tooth pain', 'Extraction recommended', 'X-ray taken', 400.00, 3, 1, 3, NULL),
('2026-04-11', 'Root canal needed', 'Temporary filling placed', 'Return in 2 weeks', 1500.00, 1, 3, 4, NULL);
GO

-- إضافة فواتير تجريبية
INSERT INTO INVOICE (InvoiceNumber, InvoiceDate, PaymentDate, Amount, PaymentMethod, VisitID)
VALUES 
('INV001', '2026-04-13', '2026-04-13', 500.00, 'Cash', 1),
('INV002', '2026-04-13', '2026-04-13', 300.00, 'Credit Card', 2),
('INV003', '2026-04-12', '2026-04-12', 400.00, 'Cash', 3),
('INV004', '2026-04-11', '2026-04-11', 1500.00, 'Credit Card', 4);
GO

-- التحقق من البيانات
-- ============================================
SELECT 'Appointments' AS Type, COUNT(*) AS Count FROM APPOINTMENT
UNION ALL
SELECT 'Visits', COUNT(*) FROM VISIT
UNION ALL
SELECT 'Invoices', COUNT(*) FROM INVOICE;
GO

-- ============================================
-- VERIFICATION
-- ============================================
SELECT 'Total Patients' AS Info, COUNT(*) AS Count FROM PATIENT;
SELECT 'Total Doctors' AS Info, COUNT(*) AS Count FROM DOCTOR;
SELECT 'Total Treatments' AS Info, COUNT(*) AS Count FROM TREATMENT_TYPE;
SELECT 'Total Appointments' AS Info, COUNT(*) AS Count FROM APPOINTMENT;
SELECT 'Total Visits' AS Info, COUNT(*) AS Count FROM VISIT;
SELECT 'Total Invoices' AS Info, COUNT(*) AS Count FROM INVOICE;
GO

PRINT '=========================================';
PRINT 'Database created successfully!';
PRINT 'All tables are ready.';
PRINT '=========================================';
GO