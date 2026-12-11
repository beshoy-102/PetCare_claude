namespace PetCare.Web.Models;

public class AppUser { public int UserId; public string Email; public string Role; public string FirstName; public string LastName; public int? StaffId; public List<string> Phones = new(); public bool Active = true;
    public string FullName => FirstName + " " + LastName; }
public class Staff { public int StaffId; public int UserId; public string Profession; public DateTime HireDate; public List<string> Specializations = new(); public List<ScheduleDay> Schedule = new(); public string Name; public string Bio; }
public class ScheduleDay { public string Day; public string Start; public string End; }
public class Pet { public int PetId; public string Name; public string Species; public string Breed; public DateTime BirthDate; public int OwnerId; public List<string> Photos = new();
    public string Age { get { var d = DateTime.Today - BirthDate; var y = (int)(d.TotalDays / 365.25); var m = (int)((d.TotalDays % 365.25) / 30.4); return y > 0 ? $"{y}y {m}m" : $"{m} months"; } }
    public string Emoji => Species switch { "Dog" => "🐶", "Cat" => "🐱", "Rabbit" => "🐰", "Bird" => "🦜", "Hamster" => "🐹", _ => "🐾" }; }
public class Appointment { public int AppointmentId; public DateTime DateTime; public string Status; public string Type; public int OwnerId; public int StaffId; public int PetId; public int? RecordId; public string Reason; }
public class MedicalRecord { public int RecordId; public string Diagnosis; public string ExamResults; public DateTime RecordDate; public int StaffId; public int PetId; public int? AppointmentId; }
public class Treatment { public int TreatmentNo; public int RecordId; public string Description; public string Dosage; public string Duration; public int? MedicationId; }
public class Medication { public int MedicationId; public string Name; public string Description; public int Quantity; public DateTime ExpiryDate; }
public class Vaccine { public int VaccineId; public string Name; public string Description; public int Quantity; }
public class VaccinationRecord { public int VaccinationId; public DateTime DateGiven; public DateTime? NextDueDate; public int PetId; public int VaccineId; }
public class Location { public int LocationId; public string Name; public string Address; public string Coordinates; public string LocationType; }
public class LostFoundReport { public int ReportId; public string ReportType; public string Description; public DateTime ReportDate; public string Status; public int UserId; public int LocationId; public string PetName; public string Species; }
public class PetMatch { public int MatchId; public int MatchScore; public DateTime MatchDate; public string Status; public int LostReportId; public int FoundReportId; }
public class Publication { public int PublicationId; public string Title; public string Authors; public string Journal; public int Year; public string Summary; }
public class ServiceInfo { public string Name; public string Icon; public string Description; public string Price; }
public class StockLog { public DateTime Date; public string Item; public string Kind; public int Change; public string By; }
