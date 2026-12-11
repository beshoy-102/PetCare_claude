/* PetCare - Application queries (SQL Server) | CSAI 202 Phase 4 - Part 1
   Organized by module. @Parameters are supplied by the application in Part 2. */
USE PetCareDB;
GO

/* ================= 1. USERS & ACCOUNTS ================= */
-- Login lookup (AUTH-01)
SELECT user_id, role, first_name, last_name, staff_id FROM [User] WHERE email = @Email AND password_hash = @PasswordHash;
-- Register pet owner (AUTH-02)
INSERT INTO [User] (email, password_hash, role, first_name, last_name) VALUES (@Email, @PasswordHash, 'PetOwner', @FirstName, @LastName);
INSERT INTO User_Phone (phone, user_id) VALUES (@Phone, SCOPE_IDENTITY());
-- List users with phones (ADM-02)
SELECT u.user_id, u.first_name + ' ' + u.last_name AS full_name, u.email, u.role, STRING_AGG(p.phone, ', ') AS phones
FROM [User] u LEFT JOIN User_Phone p ON p.user_id = u.user_id GROUP BY u.user_id, u.first_name, u.last_name, u.email, u.role ORDER BY u.user_id;
-- Update user / change role (ADM-02)
UPDATE [User] SET first_name = @FirstName, last_name = @LastName, email = @Email, role = @Role WHERE user_id = @UserId;
-- Update own profile / add phone (OWN-09)
INSERT INTO User_Phone (phone, user_id) VALUES (@Phone, @UserId);
DELETE FROM User_Phone WHERE phone = @Phone AND user_id = @UserId;
-- Delete user (ADM-02)
DELETE FROM [User] WHERE user_id = @UserId;

/* ================= 2. PETS ================= */
-- My pets (OWN-02)
SELECT pet_id, name, species, breed, birth_date, DATEDIFF(YEAR, birth_date, GETDATE()) AS age_years FROM Pet WHERE user_id = @OwnerId;
-- Pet details + photos (OWN-03)
SELECT p.*, DATEDIFF(MONTH, p.birth_date, GETDATE()) AS age_months FROM Pet p WHERE p.pet_id = @PetId;
SELECT photo_id, image_url, upload_date FROM PetPhoto WHERE pet_id = @PetId;
-- Add / update pet (OWN-02)
INSERT INTO Pet (name, species, breed, birth_date, user_id) VALUES (@Name, @Species, @Breed, @BirthDate, @OwnerId);
UPDATE Pet SET name = @Name, species = @Species, breed = @Breed, birth_date = @BirthDate WHERE pet_id = @PetId;
-- Receptionist: search owners & pets (REC-04) - no medical data
SELECT u.user_id, u.first_name + ' ' + u.last_name AS owner, u.email, p.pet_id, p.name AS pet, p.species, p.breed
FROM [User] u LEFT JOIN Pet p ON p.user_id = u.user_id
WHERE u.role = 'PetOwner' AND (u.first_name LIKE '%' + @Term + '%' OR u.last_name LIKE '%' + @Term + '%' OR u.email LIKE '%' + @Term + '%'
      OR p.name LIKE '%' + @Term + '%' OR p.species LIKE '%' + @Term + '%' OR p.breed LIKE '%' + @Term + '%');

/* ================= 3. APPOINTMENTS ================= */
-- Owner: my appointments (OWN-01, OWN-05)
SELECT a.appointment_id, a.date_time, a.status, a.type, p.name AS pet, su.first_name + ' ' + su.last_name AS vet
FROM Appointment a JOIN Pet p ON p.pet_id = a.pet_id JOIN Staff s ON s.staff_id = a.staff_id JOIN [User] su ON su.user_id = s.user_id
WHERE a.user_id = @OwnerId ORDER BY a.date_time DESC;
-- Book appointment (OWN-04)
INSERT INTO Appointment (date_time, status, type, user_id, staff_id, pet_id) VALUES (@DateTime, 'Pending', @Type, @OwnerId, @StaffId, @PetId);
-- Reschedule / cancel / confirm / check-in / complete (OWN-05, REC-02, REC-06)
UPDATE Appointment SET date_time = @NewDateTime, staff_id = @StaffId WHERE appointment_id = @AppointmentId;
UPDATE Appointment SET status = @Status WHERE appointment_id = @AppointmentId;
-- Vet: today's and upcoming appointments (VET-01, VET-02)
SELECT a.appointment_id, a.date_time, a.type, a.status, p.name AS pet, p.species, o.first_name + ' ' + o.last_name AS owner
FROM Appointment a JOIN Pet p ON p.pet_id = a.pet_id JOIN [User] o ON o.user_id = a.user_id
WHERE a.staff_id = @StaffId AND CAST(a.date_time AS DATE) = CAST(GETDATE() AS DATE) ORDER BY a.date_time;
SELECT a.appointment_id, a.date_time, a.type, a.status, p.name AS pet FROM Appointment a JOIN Pet p ON p.pet_id = a.pet_id
WHERE a.staff_id = @StaffId AND a.date_time > GETDATE() AND a.status <> 'Cancelled' ORDER BY a.date_time;
-- Receptionist/Admin: all appointments with filters (REC-02, ADM-07)
SELECT a.appointment_id, a.date_time, a.type, a.status, p.name AS pet, o.first_name + ' ' + o.last_name AS owner, v.first_name + ' ' + v.last_name AS vet
FROM Appointment a JOIN Pet p ON p.pet_id = a.pet_id JOIN [User] o ON o.user_id = a.user_id JOIN Staff s ON s.staff_id = a.staff_id JOIN [User] v ON v.user_id = s.user_id
WHERE (@Status IS NULL OR a.status = @Status) AND (@Type IS NULL OR a.type = @Type) ORDER BY a.date_time DESC;
-- Emergency requests waiting (REC-03)
SELECT a.appointment_id, a.date_time, a.status, p.name AS pet, p.species, o.first_name + ' ' + o.last_name AS owner
FROM Appointment a JOIN Pet p ON p.pet_id = a.pet_id JOIN [User] o ON o.user_id = a.user_id WHERE a.type = 'Emergency' ORDER BY a.date_time DESC;

/* ================= 4. MEDICAL RECORDS & TREATMENTS ================= */
-- Pet medical history with treatments (OWN-06, VET-03)
SELECT r.record_id, r.record_date, r.diagnosis, r.exam_results, su.first_name + ' ' + su.last_name AS vet,
       t.treatment_no, t.description AS treatment, m.name AS medication, t.dosage, t.duration
FROM MedicalRecord r JOIN Staff s ON s.staff_id = r.staff_id JOIN [User] su ON su.user_id = s.user_id
LEFT JOIN Treatment t ON t.record_id = r.record_id LEFT JOIN Medication m ON m.medication_id = t.medication_id
WHERE r.pet_id = @PetId ORDER BY r.record_date DESC, t.treatment_no;
-- Create / update medical record (VET-04)
INSERT INTO MedicalRecord (diagnosis, exam_results, record_date, staff_id, pet_id, appointment_id) VALUES (@Diagnosis, @ExamResults, @RecordDate, @StaffId, @PetId, @AppointmentId);
UPDATE MedicalRecord SET diagnosis = @Diagnosis, exam_results = @ExamResults WHERE record_id = @RecordId;
UPDATE Appointment SET record_id = @RecordId, status = 'Completed' WHERE appointment_id = @AppointmentId;
-- Add treatment (VET-05)
INSERT INTO Treatment (treatment_no, record_id, description, dosage, duration, medication_id)
VALUES ((SELECT ISNULL(MAX(treatment_no), 0) + 1 FROM Treatment WHERE record_id = @RecordId), @RecordId, @Description, @Dosage, @Duration, @MedicationId);

/* ================= 5. VACCINATIONS ================= */
-- Vaccination history (OWN-07, VET-03)
SELECT vr.vaccination_id, v.name AS vaccine, vr.date_given, vr.next_due_date,
       CASE WHEN vr.next_due_date < CAST(GETDATE() AS DATE) THEN 'Overdue' WHEN vr.next_due_date <= DATEADD(DAY, 30, GETDATE()) THEN 'Due soon' ELSE 'Up to date' END AS status
FROM VaccinationRecord vr JOIN Vaccine v ON v.vaccine_id = vr.vaccine_id WHERE vr.pet_id = @PetId ORDER BY vr.date_given DESC;
-- Record a vaccination and reduce stock (VET-06)
BEGIN TRANSACTION;
  INSERT INTO VaccinationRecord (date_given, next_due_date, pet_id, vaccine_id) VALUES (@DateGiven, @NextDueDate, @PetId, @VaccineId);
  UPDATE Vaccine SET quantity = quantity - 1 WHERE vaccine_id = @VaccineId AND quantity > 0;
COMMIT;

/* ================= 6. INVENTORY ================= */
-- Catalog / availability (PUB-05, VET-07)
SELECT medication_id, name, description, quantity, expiry_date FROM Medication WHERE expiry_date >= CAST(GETDATE() AS DATE) ORDER BY name;
SELECT vaccine_id, name, description, quantity FROM Vaccine ORDER BY name;
-- Add / edit / update quantity (INV-02, INV-03)
INSERT INTO Medication (name, description, quantity, expiry_date) VALUES (@Name, @Description, @Quantity, @ExpiryDate);
UPDATE Medication SET name = @Name, description = @Description, expiry_date = @ExpiryDate WHERE medication_id = @MedicationId;
UPDATE Medication SET quantity = quantity + @Delta WHERE medication_id = @MedicationId AND quantity + @Delta >= 0;
INSERT INTO Vaccine (name, description, quantity) VALUES (@Name, @Description, @Quantity);
UPDATE Vaccine SET quantity = quantity + @Delta WHERE vaccine_id = @VaccineId AND quantity + @Delta >= 0;
-- Dashboard counts (INV-01)
SELECT (SELECT COUNT(*) FROM Medication) AS total_medications, (SELECT COUNT(*) FROM Vaccine) AS total_vaccines,
       (SELECT COUNT(*) FROM Medication WHERE quantity <= @LowLimit) + (SELECT COUNT(*) FROM Vaccine WHERE quantity <= @LowLimit) AS low_stock_items;
-- Low stock & expiry alerts (INV-05)
SELECT 'Medication' AS item_type, name, quantity, expiry_date FROM Medication WHERE quantity <= @LowLimit
UNION ALL SELECT 'Vaccine', name, quantity, NULL FROM Vaccine WHERE quantity <= @LowLimit;
SELECT name, quantity, expiry_date, CASE WHEN expiry_date < CAST(GETDATE() AS DATE) THEN 'Expired' ELSE 'Near expiry' END AS state
FROM Medication WHERE expiry_date <= DATEADD(DAY, 30, GETDATE()) ORDER BY expiry_date;
-- Record who manages which stock item (Manages_Stock)
INSERT INTO Manages_Stock_Medication (staff_id, medication_id) VALUES (@StaffId, @MedicationId);

/* ================= 7. STAFF & SCHEDULES ================= */
-- Team page (PUB-04)
SELECT s.staff_id, u.first_name + ' ' + u.last_name AS name, s.profession,
       (SELECT STRING_AGG(sp.specialization, ', ') FROM Staff_Specialization sp WHERE sp.staff_id = s.staff_id) AS specializations
FROM Staff s JOIN [User] u ON u.user_id = s.user_id ORDER BY s.profession, name;
-- Schedule (VET-08, REC-07, ADM-05)
SELECT day_of_week, start_time, end_time FROM StaffSchedule WHERE staff_id = @StaffId;
INSERT INTO StaffSchedule (day_of_week, staff_id, start_time, end_time) VALUES (@Day, @StaffId, @Start, @End);
UPDATE StaffSchedule SET start_time = @Start, end_time = @End WHERE day_of_week = @Day AND staff_id = @StaffId;
DELETE FROM StaffSchedule WHERE day_of_week = @Day AND staff_id = @StaffId;
-- Vets working on a given weekday (REC-07)
SELECT u.first_name + ' ' + u.last_name AS vet, sc.start_time, sc.end_time FROM StaffSchedule sc JOIN Staff s ON s.staff_id = sc.staff_id JOIN [User] u ON u.user_id = s.user_id
WHERE s.profession = 'Veterinarian' AND sc.day_of_week = DATENAME(WEEKDAY, @Date);
-- Staff CRUD & specializations (ADM-03, ADM-04)
INSERT INTO Staff (profession, hire_date, user_id) VALUES (@Profession, @HireDate, @UserId);
UPDATE [User] SET staff_id = SCOPE_IDENTITY() WHERE user_id = @UserId;
INSERT INTO Staff_Specialization (specialization, staff_id) VALUES (@Specialization, @StaffId);
DELETE FROM Staff_Specialization WHERE specialization = @Specialization AND staff_id = @StaffId;

/* ================= 8. LOST & FOUND ================= */
-- Public / admin report list (PUB-07, ADM-10)
SELECT r.report_id, r.report_type, r.description, r.report_date, r.status, l.name AS location, u.first_name + ' ' + u.last_name AS reporter
FROM LostFoundReport r JOIN Location l ON l.location_id = r.location_id JOIN [User] u ON u.user_id = r.user_id ORDER BY r.report_date DESC;
-- My reports with potential matches (OWN-08)
SELECT r.report_id, r.report_type, r.status, m.match_id, m.match_score, m.status AS match_status, m.lost_report_id, m.found_report_id
FROM LostFoundReport r LEFT JOIN PetMatch m ON r.report_id IN (m.lost_report_id, m.found_report_id) WHERE r.user_id = @OwnerId;
-- Submit report (OWN-08)
INSERT INTO LostFoundReport (report_type, description, report_date, status, user_id, location_id) VALUES (@Type, @Description, GETDATE(), 'Open', @OwnerId, @LocationId);
-- Update report status (ADM-10)
UPDATE LostFoundReport SET status = @Status WHERE report_id = @ReportId;
-- Matches (ADM-11)
SELECT m.match_id, m.match_score, m.match_date, m.status, lr.description AS lost_description, fr.description AS found_description
FROM PetMatch m JOIN LostFoundReport lr ON lr.report_id = m.lost_report_id JOIN LostFoundReport fr ON fr.report_id = m.found_report_id ORDER BY m.match_score DESC;
UPDATE PetMatch SET status = @Status WHERE match_id = @MatchId;

/* ================= 9. RESEARCH ================= */
SELECT publication_id, title, authors, journal, publication_year, summary FROM ResearchPublication ORDER BY publication_year DESC;
INSERT INTO ResearchPublication (title, authors, journal, publication_year, summary, user_id) VALUES (@Title, @Authors, @Journal, @Year, @Summary, @AdminId);
UPDATE ResearchPublication SET title = @Title, authors = @Authors, journal = @Journal, publication_year = @Year, summary = @Summary WHERE publication_id = @PublicationId;
DELETE FROM ResearchPublication WHERE publication_id = @PublicationId;

/* ================= 10. REPORTS & STATISTICS (ADM-01, ADM-12) ================= */
SELECT status, type, COUNT(*) AS total FROM Appointment GROUP BY status, type ORDER BY status;
SELECT u.first_name + ' ' + u.last_name AS vet, COUNT(*) AS appointments FROM Appointment a JOIN Staff s ON s.staff_id = a.staff_id JOIN [User] u ON u.user_id = s.user_id GROUP BY u.first_name, u.last_name ORDER BY appointments DESC;
SELECT species, COUNT(*) AS pets FROM Pet GROUP BY species ORDER BY pets DESC;
SELECT report_type, status, COUNT(*) AS total FROM LostFoundReport GROUP BY report_type, status;
SELECT FORMAT(date_time, 'yyyy-MM') AS month, COUNT(*) AS appointments FROM Appointment GROUP BY FORMAT(date_time, 'yyyy-MM') ORDER BY month;
SELECT v.name, COUNT(*) AS doses_given FROM VaccinationRecord vr JOIN Vaccine v ON v.vaccine_id = vr.vaccine_id GROUP BY v.name ORDER BY doses_given DESC;
SELECT (SELECT COUNT(*) FROM [User] WHERE role = 'PetOwner') AS owners, (SELECT COUNT(*) FROM Staff) AS staff, (SELECT COUNT(*) FROM Pet) AS pets, (SELECT COUNT(*) FROM Appointment) AS appointments;
GO
