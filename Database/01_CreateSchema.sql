/* PetCare - Schema (SQL Server)  | CSAI 202 Phase 4 - Part 1
   Based on PetCare_Scheme_Final. One addition: [User].password_hash (needed for login in Part 2). */
IF DB_ID('PetCareDB') IS NULL CREATE DATABASE PetCareDB;
GO
USE PetCareDB;
GO

CREATE TABLE [User] (
    user_id        INT IDENTITY(1,1) PRIMARY KEY,
    email          NVARCHAR(120) NOT NULL UNIQUE,
    password_hash  NVARCHAR(255)  NOT NULL DEFAULT 'demo',   -- added for Part 2 login
    role           NVARCHAR(30)   NOT NULL CHECK (role IN ('PetOwner','Veterinarian','Receptionist','InventoryStaff','Admin')),
    first_name     NVARCHAR(50)   NOT NULL,
    last_name      NVARCHAR(50)   NOT NULL,
    staff_id       INT NULL                                   -- FK added after Staff exists
);
CREATE TABLE User_Phone (
    phone    NVARCHAR(20) NOT NULL,
    user_id  INT NOT NULL REFERENCES [User](user_id) ON DELETE CASCADE,
    PRIMARY KEY (phone, user_id)
);
CREATE TABLE Staff (
    staff_id    INT IDENTITY(1,1) PRIMARY KEY,
    profession  NVARCHAR(50) NOT NULL,
    hire_date   DATE NOT NULL,
    user_id     INT NOT NULL REFERENCES [User](user_id)
);
ALTER TABLE [User] ADD CONSTRAINT FK_User_Staff FOREIGN KEY (staff_id) REFERENCES Staff(staff_id);

CREATE TABLE StaffSchedule (
    day_of_week NVARCHAR(10) NOT NULL,
    staff_id    INT NOT NULL REFERENCES Staff(staff_id) ON DELETE CASCADE,
    start_time  TIME NOT NULL,
    end_time    TIME NOT NULL,
    PRIMARY KEY (day_of_week, staff_id)
);
CREATE TABLE Staff_Specialization (
    specialization NVARCHAR(80) NOT NULL,
    staff_id       INT NOT NULL REFERENCES Staff(staff_id) ON DELETE CASCADE,
    PRIMARY KEY (specialization, staff_id)
);
CREATE TABLE ResearchPublication (
    publication_id   INT IDENTITY(1,1) PRIMARY KEY,
    title            NVARCHAR(255) NOT NULL,
    authors          NVARCHAR(255) NOT NULL,
    journal          NVARCHAR(150),
    publication_year INT,
    summary          NVARCHAR(MAX),
    user_id          INT NOT NULL REFERENCES [User](user_id)
);
CREATE TABLE Pet (
    pet_id     INT IDENTITY(1,1) PRIMARY KEY,
    name       NVARCHAR(50) NOT NULL,
    species    NVARCHAR(30) NOT NULL,
    breed      NVARCHAR(60),
    birth_date DATE,
    user_id    INT NOT NULL REFERENCES [User](user_id)
);
CREATE TABLE Location (
    location_id   INT IDENTITY(1,1) PRIMARY KEY,
    name          NVARCHAR(100) NOT NULL,
    address       NVARCHAR(200),
    coordinates   NVARCHAR(50),
    location_type NVARCHAR(40)
);
CREATE TABLE LostFoundReport (
    report_id   INT IDENTITY(1,1) PRIMARY KEY,
    report_type NVARCHAR(10) NOT NULL CHECK (report_type IN ('Lost','Found')),
    description NVARCHAR(500),
    report_date DATE NOT NULL,
    status      NVARCHAR(20) NOT NULL DEFAULT 'Open',
    user_id     INT NOT NULL REFERENCES [User](user_id),
    location_id INT NOT NULL REFERENCES Location(location_id)
);
CREATE TABLE PetMatch (
    match_id        INT IDENTITY(1,1) PRIMARY KEY,
    match_score     INT CHECK (match_score BETWEEN 0 AND 100),
    match_date      DATE NOT NULL,
    status          NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    lost_report_id  INT NOT NULL REFERENCES LostFoundReport(report_id),
    found_report_id INT NOT NULL REFERENCES LostFoundReport(report_id)
);
CREATE TABLE PetPhoto (
    photo_id    INT IDENTITY(1,1) PRIMARY KEY,
    image_url   NVARCHAR(300) NOT NULL,
    upload_date DATE NOT NULL,
    report_id   INT NULL REFERENCES LostFoundReport(report_id),
    pet_id      INT NULL REFERENCES Pet(pet_id)
);
CREATE TABLE Vaccine (
    vaccine_id  INT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(80) NOT NULL,
    description NVARCHAR(300),
    quantity    INT NOT NULL DEFAULT 0 CHECK (quantity >= 0)
);
CREATE TABLE VaccinationRecord (
    vaccination_id INT IDENTITY(1,1) PRIMARY KEY,
    date_given     DATE NOT NULL,
    next_due_date  DATE NULL,
    pet_id         INT NOT NULL REFERENCES Pet(pet_id),
    vaccine_id     INT NOT NULL REFERENCES Vaccine(vaccine_id)
);
CREATE TABLE Medication (
    medication_id INT IDENTITY(1,1) PRIMARY KEY,
    name          NVARCHAR(100) NOT NULL,
    description   NVARCHAR(300),
    quantity      INT NOT NULL DEFAULT 0 CHECK (quantity >= 0),
    expiry_date   DATE NOT NULL
);
CREATE TABLE Appointment (
    appointment_id INT IDENTITY(1,1) PRIMARY KEY,
    date_time      DATETIME2 NOT NULL,
    status         NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (status IN ('Pending','Confirmed','Checked-in','Completed','Cancelled')),
    type           NVARCHAR(20) NOT NULL CHECK (type IN ('Regular','Emergency')),
    user_id        INT NOT NULL REFERENCES [User](user_id),
    staff_id       INT NOT NULL REFERENCES Staff(staff_id),
    pet_id         INT NOT NULL REFERENCES Pet(pet_id),
    record_id      INT NULL                                    -- FK added after MedicalRecord exists
);
CREATE TABLE MedicalRecord (
    record_id      INT IDENTITY(1,1) PRIMARY KEY,
    diagnosis      NVARCHAR(300) NOT NULL,
    exam_results   NVARCHAR(MAX),
    record_date    DATE NOT NULL,
    staff_id       INT NOT NULL REFERENCES Staff(staff_id),
    pet_id         INT NOT NULL REFERENCES Pet(pet_id),
    appointment_id INT NULL REFERENCES Appointment(appointment_id)
);
ALTER TABLE Appointment ADD CONSTRAINT FK_Appointment_Record FOREIGN KEY (record_id) REFERENCES MedicalRecord(record_id);

CREATE TABLE Treatment (
    treatment_no  INT NOT NULL,
    record_id     INT NOT NULL REFERENCES MedicalRecord(record_id) ON DELETE CASCADE,
    description   NVARCHAR(300) NOT NULL,
    dosage        NVARCHAR(100),
    duration      NVARCHAR(50),
    medication_id INT NULL REFERENCES Medication(medication_id),
    PRIMARY KEY (treatment_no, record_id)
);
CREATE TABLE Manages_Stock_Medication (
    staff_id      INT NOT NULL REFERENCES Staff(staff_id),
    medication_id INT NOT NULL REFERENCES Medication(medication_id),
    PRIMARY KEY (staff_id, medication_id)
);
CREATE TABLE Manages_Stock_Vaccine (
    staff_id   INT NOT NULL REFERENCES Staff(staff_id),
    vaccine_id INT NOT NULL REFERENCES Vaccine(vaccine_id),
    PRIMARY KEY (staff_id, vaccine_id)
);
GO
