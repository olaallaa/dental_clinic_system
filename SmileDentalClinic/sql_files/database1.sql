
USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'SmileDentalClinic')
    DROP DATABASE SmileDentalClinic;
GO

-- Create database
CREATE DATABASE SmileDentalClinic;
GO

USE SmileDentalClinic;
GO

-- ============================================
-- 1. USER Table (for login)
-- ============================================
CREATE TABLE [USER] (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    LastLogin DATETIME NULL
);
GO

-- ============================================
-- 2. PATIENT Table
-- ============================================
CREATE TABLE PATIENT (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    PatientNumber NVARCHAR(20) UNIQUE NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    DateOfBirth DATE NULL,
    Address NVARCHAR(200) NULL,
    Gender NVARCHAR(10) NULL,
    RegistrationDate DATE DEFAULT CAST(GETDATE() AS DATE),
    IsActive BIT DEFAULT 1
);
GO

-- ============================================
-- 3. DOCTOR Table
-- ============================================
CREATE TABLE DOCTOR (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    DoctorNumber NVARCHAR(20) UNIQUE NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Specialization NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) NULL,
    IsActive BIT DEFAULT 1
);
GO

-- ============================================
-- 4. DOCTOR_SCHEDULE Table
-- ============================================
CREATE TABLE DOCTOR_SCHEDULE (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    DoctorID INT NOT NULL,
    DayOfWeek NVARCHAR(10) NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (DoctorID) REFERENCES DOCTOR(DoctorID) ON DELETE CASCADE,
    CONSTRAINT CHK_Schedule_Time CHECK (EndTime > StartTime),
    CONSTRAINT CHK_Schedule_DayOfWeek CHECK (DayOfWeek IN ('Saturday','Sunday','Monday','Tuesday','Wednesday','Thursday','Friday'))
);
GO

-- ============================================
-- 5. TREATMENT_TYPE Table
-- ============================================
CREATE TABLE TREATMENT_TYPE (
    TreatmentID INT IDENTITY(1,1) PRIMARY KEY,
    TreatmentCode NVARCHAR(10) UNIQUE NOT NULL,
    TreatmentName NVARCHAR(50) NOT NULL,
    DefaultCost DECIMAL(10,2) NOT NULL,
    IsActive BIT DEFAULT 1,
    CONSTRAINT CHK_Treatment_Cost CHECK (DefaultCost >= 0)
);
GO

-- ============================================
-- 6. APPOINTMENT Table
-- ============================================
CREATE TABLE APPOINTMENT (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Duration INT DEFAULT 30,
    Status NVARCHAR(20) DEFAULT 'Scheduled',
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PatientID) REFERENCES PATIENT(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES DOCTOR(DoctorID),
    -- REMOVED: CONSTRAINT UQ_Doctor_Time UNIQUE (DoctorID, AppointmentDate, AppointmentTime),
    CONSTRAINT CHK_Appointment_Status CHECK (Status IN ('Scheduled','Completed','Cancelled')),
    CONSTRAINT CHK_Appointment_Duration CHECK (Duration IN (15,30,45,60,90,120))
);
GO

-- ============================================
-- 7. VISIT Table
-- ============================================
CREATE TABLE VISIT (
    VisitID INT IDENTITY(1,1) PRIMARY KEY,
    VisitDate DATE NOT NULL,
    Diagnosis NVARCHAR(500) NULL,
    TreatmentNotes NVARCHAR(500) NULL,
    DoctorNotes NVARCHAR(500) NULL,
    TotalCost DECIMAL(10,2) DEFAULT 0,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    AppointmentID INT NULL,
    FOREIGN KEY (PatientID) REFERENCES PATIENT(PatientID),
    FOREIGN KEY (DoctorID) REFERENCES DOCTOR(DoctorID),
    FOREIGN KEY (AppointmentID) REFERENCES APPOINTMENT(AppointmentID),
    CONSTRAINT CHK_Visit_Cost CHECK (TotalCost >= 0),
    CONSTRAINT CHK_Visit_PaymentStatus CHECK (PaymentStatus IN ('Pending','Paid','Partial','Refunded'))
);
GO

-- ============================================
-- 8. VISIT_TREATMENT Table
-- ============================================
CREATE TABLE VISIT_TREATMENT (
    VisitTreatmentID INT IDENTITY(1,1) PRIMARY KEY,
    VisitID INT NOT NULL,
    TreatmentID INT NOT NULL,
    Quantity INT DEFAULT 1,
    Cost DECIMAL(10,2) NOT NULL,
    Notes NVARCHAR(200) NULL,
    FOREIGN KEY (VisitID) REFERENCES VISIT(VisitID),
    FOREIGN KEY (TreatmentID) REFERENCES TREATMENT_TYPE(TreatmentID),
    CONSTRAINT CHK_VisitTrt_Quantity CHECK (Quantity > 0),
    CONSTRAINT CHK_VisitTrt_Cost CHECK (Cost >= 0)
);
GO

-- ============================================
-- 9. INVOICE Table
-- ============================================
CREATE TABLE INVOICE (
    InvoiceID INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(20) UNIQUE NOT NULL,
    InvoiceDate DATE DEFAULT CAST(GETDATE() AS DATE),
    PaymentDate DATETIME NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(20) DEFAULT 'Cash',
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    VisitID INT NOT NULL,
    FOREIGN KEY (VisitID) REFERENCES VISIT(VisitID),
    CONSTRAINT UQ_Invoice_Visit UNIQUE (VisitID),
    CONSTRAINT CHK_Invoice_Amount CHECK (Amount >= 0),
    CONSTRAINT CHK_Invoice_PaymentMethod CHECK (PaymentMethod IN ('Cash','Credit Card','Debit Card','Insurance','Bank Transfer')),
    CONSTRAINT CHK_Invoice_PaymentStatus CHECK (PaymentStatus IN ('Pending','Paid','Cancelled','Refunded'))
);
GO

-- ============================================
-- INDEXES
-- ============================================
CREATE INDEX IX_PATIENT_Phone ON PATIENT(Phone);
CREATE INDEX IX_PATIENT_Name ON PATIENT(Name);
CREATE INDEX IX_DOCTOR_Specialization ON DOCTOR(Specialization);
CREATE INDEX IX_DOCTOR_SCHEDULE_DoctorID ON DOCTOR_SCHEDULE(DoctorID);
CREATE INDEX IX_APPOINTMENT_Date ON APPOINTMENT(AppointmentDate);
CREATE INDEX IX_APPOINTMENT_PatientID ON APPOINTMENT(PatientID);
CREATE INDEX IX_APPOINTMENT_DoctorID ON APPOINTMENT(DoctorID);
CREATE INDEX IX_VISIT_PatientID ON VISIT(PatientID);
CREATE INDEX IX_VISIT_DoctorID ON VISIT(DoctorID);
CREATE INDEX IX_VISIT_VisitDate ON VISIT(VisitDate);
CREATE INDEX IX_VISIT_TREATMENT_VisitID ON VISIT_TREATMENT(VisitID);
CREATE INDEX IX_INVOICE_VisitID ON INVOICE(VisitID);
CREATE INDEX IX_INVOICE_InvoiceDate ON INVOICE(InvoiceDate);
GO

PRINT '=========================================';
PRINT 'DATABASE CREATED SUCCESSFULLY!';
PRINT 'Changes:';
PRINT '  - Removed UQ_Doctor_Time constraint';
PRINT '  - Appointment statuses: Scheduled, Completed, Cancelled';
PRINT '=========================================';
GO