using PetCare.Web.Models;
namespace PetCare.Web.Data;

// Static demo data used for Phase 4 - Part 1 (GUI only). Part 2 replaces this with SQL Server queries.
public static class SampleData
{
    public const int CurrentOwnerId = 1;   // Sara Hassan
    public const int CurrentVetStaffId = 1; // Dr. Omar Khaled
    public static DateTime Today => DateTime.Today;
    static DateTime D(int days, int h = 9, int m = 0) => DateTime.Today.AddDays(days).AddHours(h).AddMinutes(m);

    static ScheduleDay S(string d, string a, string b) => new() { Day = d, Start = a, End = b };

    public static List<AppUser> Users = new()
    {
        new(){UserId=1,Email="owner@petcare.com",Role="PetOwner",FirstName="Sara",LastName="Hassan",Phones={"01012345678","01198765432"}},
        new(){UserId=2,Email="mona.adel@mail.com",Role="PetOwner",FirstName="Mona",LastName="Adel",Phones={"01223456789"}},
        new(){UserId=3,Email="karim.fathy@mail.com",Role="PetOwner",FirstName="Karim",LastName="Fathy",Phones={"01555123456"}},
        new(){UserId=4,Email="nour.samir@mail.com",Role="PetOwner",FirstName="Nour",LastName="Samir",Phones={"01099887766"}},
        new(){UserId=5,Email="vet@petcare.com",Role="Veterinarian",FirstName="Omar",LastName="Khaled",StaffId=1,Phones={"01011112222"}},
        new(){UserId=6,Email="layla.nabil@petcare.com",Role="Veterinarian",FirstName="Layla",LastName="Nabil",StaffId=2,Phones={"01033334444"}},
        new(){UserId=7,Email="reception@petcare.com",Role="Receptionist",FirstName="Huda",LastName="Mostafa",StaffId=3,Phones={"01055556666"}},
        new(){UserId=8,Email="inventory@petcare.com",Role="InventoryStaff",FirstName="Tarek",LastName="Ibrahim",StaffId=4,Phones={"01077778888"}},
        new(){UserId=9,Email="admin@petcare.com",Role="Admin",FirstName="Admin",LastName="PetCare",Phones={"01000000000"}},
        new(){UserId=10,Email="youssef.ali@petcare.com",Role="Veterinarian",FirstName="Youssef",LastName="Ali",StaffId=5,Phones={"01066667777"},Active=false},
    };
    public static AppUser User(int id) => Users.First(u => u.UserId == id);
    public static string UserName(int id) => User(id).FullName;

    public static List<Staff> StaffList = new()
    {
        new(){StaffId=1,UserId=5,Name="Dr. Omar Khaled",Profession="Veterinarian",HireDate=new DateTime(2019,3,1),Specializations={"Surgery","Orthopedics"},Bio="Leads our surgical unit with 10+ years of experience.",
            Schedule={S("Sunday","09:00","15:00"),S("Monday","09:00","15:00"),S("Tuesday","09:00","15:00"),S("Wednesday","12:00","18:00")}},
        new(){StaffId=2,UserId=6,Name="Dr. Layla Nabil",Profession="Veterinarian",HireDate=new DateTime(2021,9,15),Specializations={"Dermatology","Internal Medicine"},Bio="Passionate about preventive care and skin disorders.",
            Schedule={S("Monday","12:00","18:00"),S("Wednesday","09:00","15:00"),S("Thursday","09:00","15:00"),S("Saturday","10:00","16:00")}},
        new(){StaffId=3,UserId=7,Name="Huda Mostafa",Profession="Receptionist",HireDate=new DateTime(2022,1,10),Specializations={"Customer Care"},Bio="The friendly face of PetCare at the front desk.",
            Schedule={S("Sunday","08:00","16:00"),S("Monday","08:00","16:00"),S("Tuesday","08:00","16:00"),S("Wednesday","08:00","16:00"),S("Thursday","08:00","16:00")}},
        new(){StaffId=4,UserId=8,Name="Tarek Ibrahim",Profession="Inventory Staff",HireDate=new DateTime(2020,6,20),Specializations={"Pharmacy Stock"},Bio="Keeps every shelf stocked and every vial in date.",
            Schedule={S("Sunday","09:00","17:00"),S("Tuesday","09:00","17:00"),S("Thursday","09:00","17:00")}},
        new(){StaffId=5,UserId=10,Name="Dr. Youssef Ali",Profession="Veterinarian",HireDate=new DateTime(2018,11,5),Specializations={"Exotic Animals"},Bio="Specialist in birds and small exotic pets.",
            Schedule={S("Tuesday","12:00","18:00"),S("Friday","09:00","13:00")}},
    };
    public static Staff StaffById(int id) => StaffList.First(s => s.StaffId == id);

    public static List<Pet> Pets = new()
    {
        new(){PetId=1,Name="Max",Species="Dog",Breed="Golden Retriever",BirthDate=new DateTime(2020,5,14),OwnerId=1,Photos={"max1","max2"}},
        new(){PetId=2,Name="Luna",Species="Cat",Breed="Persian",BirthDate=new DateTime(2022,2,3),OwnerId=1,Photos={"luna1"}},
        new(){PetId=3,Name="Bella",Species="Dog",Breed="German Shepherd",BirthDate=new DateTime(2019,8,21),OwnerId=2,Photos={"bella1"}},
        new(){PetId=4,Name="Coco",Species="Bird",Breed="Cockatiel",BirthDate=new DateTime(2023,1,9),OwnerId=3},
        new(){PetId=5,Name="Oscar",Species="Cat",Breed="Siamese",BirthDate=new DateTime(2021,11,30),OwnerId=4,Photos={"oscar1"}},
        new(){PetId=6,Name="Snow",Species="Rabbit",Breed="Holland Lop",BirthDate=new DateTime(2023,6,12),OwnerId=2},
        new(){PetId=7,Name="Rocky",Species="Dog",Breed="Husky",BirthDate=new DateTime(2018,4,2),OwnerId=3,Photos={"rocky1"}},
        new(){PetId=8,Name="Mimi",Species="Cat",Breed="Domestic Shorthair",BirthDate=new DateTime(2024,3,18),OwnerId=4},
    };
    public static Pet PetById(int id) => Pets.First(p => p.PetId == id);

    public static List<Appointment> Appointments = new()
    {
        new(){AppointmentId=1,DateTime=D(0,10),Status="Confirmed",Type="Regular",OwnerId=1,StaffId=1,PetId=1,Reason="Annual check-up"},
        new(){AppointmentId=2,DateTime=D(0,11,30),Status="Checked-in",Type="Regular",OwnerId=2,StaffId=1,PetId=3,Reason="Limping on right leg"},
        new(){AppointmentId=3,DateTime=D(0,13),Status="Pending",Type="Emergency",OwnerId=3,StaffId=1,PetId=7,Reason="Ate chocolate - vomiting"},
        new(){AppointmentId=4,DateTime=D(1,9,30),Status="Confirmed",Type="Regular",OwnerId=1,StaffId=2,PetId=2,Reason="Vaccination booster"},
        new(){AppointmentId=5,DateTime=D(2,12),Status="Pending",Type="Regular",OwnerId=4,StaffId=2,PetId=5,Reason="Skin rash"},
        new(){AppointmentId=6,DateTime=D(3,10),Status="Confirmed",Type="Regular",OwnerId=2,StaffId=1,PetId=6,Reason="Dental check"},
        new(){AppointmentId=7,DateTime=D(-3,10),Status="Completed",Type="Regular",OwnerId=1,StaffId=1,PetId=1,Reason="Vaccination",RecordId=1},
        new(){AppointmentId=8,DateTime=D(-10,11),Status="Completed",Type="Emergency",OwnerId=1,StaffId=2,PetId=2,Reason="Not eating for 2 days",RecordId=2},
        new(){AppointmentId=9,DateTime=D(-20,14),Status="Completed",Type="Regular",OwnerId=2,StaffId=1,PetId=3,Reason="Routine exam",RecordId=3},
        new(){AppointmentId=10,DateTime=D(-5,9),Status="Cancelled",Type="Regular",OwnerId=4,StaffId=2,PetId=8,Reason="Kitten check-up"},
        new(){AppointmentId=11,DateTime=D(0,15),Status="Pending",Type="Emergency",OwnerId=4,StaffId=2,PetId=5,Reason="Difficulty breathing"},
        new(){AppointmentId=12,DateTime=D(5,10),Status="Pending",Type="Regular",OwnerId=3,StaffId=5,PetId=4,Reason="Wing injury follow-up"},
    };

    public static List<Medication> Medications = new()
    {
        new(){MedicationId=1,Name="Amoxicillin 250mg",Description="Broad-spectrum antibiotic",Quantity=120,ExpiryDate=Today.AddMonths(14)},
        new(){MedicationId=2,Name="Meloxicam 1.5mg/ml",Description="Anti-inflammatory and pain relief",Quantity=8,ExpiryDate=Today.AddMonths(9)},
        new(){MedicationId=3,Name="Ivermectin",Description="Antiparasitic treatment",Quantity=45,ExpiryDate=Today.AddDays(20)},
        new(){MedicationId=4,Name="Prednisolone 5mg",Description="Corticosteroid for allergies and inflammation",Quantity=60,ExpiryDate=Today.AddMonths(11)},
        new(){MedicationId=5,Name="Metronidazole",Description="Treats diarrhea and gut infections",Quantity=5,ExpiryDate=Today.AddMonths(6)},
        new(){MedicationId=6,Name="Cephalexin",Description="Antibiotic for skin infections",Quantity=75,ExpiryDate=Today.AddDays(-12)},
        new(){MedicationId=7,Name="Omeprazole",Description="Stomach acid reducer",Quantity=90,ExpiryDate=Today.AddMonths(18)},
        new(){MedicationId=8,Name="Ear Drops (Otomax)",Description="Ear infection treatment",Quantity=30,ExpiryDate=Today.AddMonths(3)},
    };
    public static List<Vaccine> Vaccines = new()
    {
        new(){VaccineId=1,Name="Rabies",Description="Annual rabies protection for dogs and cats",Quantity=60},
        new(){VaccineId=2,Name="DHPP",Description="Distemper, Hepatitis, Parvovirus, Parainfluenza (dogs)",Quantity=40},
        new(){VaccineId=3,Name="FVRCP",Description="Feline distemper and respiratory protection",Quantity=7},
        new(){VaccineId=4,Name="Bordetella",Description="Kennel cough protection",Quantity=25},
        new(){VaccineId=5,Name="Leptospirosis",Description="Bacterial infection protection for dogs",Quantity=33},
        new(){VaccineId=6,Name="FeLV",Description="Feline leukemia virus vaccine",Quantity=4},
    };
    public const int LowStockLimit = 10;

    public static List<MedicalRecord> Records = new()
    {
        new(){RecordId=1,Diagnosis="Healthy - routine vaccination",ExamResults="Weight 31kg, heart and lungs normal, temperature 38.5C",RecordDate=D(-3),StaffId=1,PetId=1,AppointmentId=7},
        new(){RecordId=2,Diagnosis="Gastritis",ExamResults="Mild dehydration, abdominal tenderness, no obstruction on X-ray",RecordDate=D(-10),StaffId=2,PetId=2,AppointmentId=8},
        new(){RecordId=3,Diagnosis="Mild hip dysplasia",ExamResults="Reduced range of motion in left hip, X-ray confirms early dysplasia",RecordDate=D(-20),StaffId=1,PetId=3,AppointmentId=9},
        new(){RecordId=4,Diagnosis="Ear infection (otitis externa)",ExamResults="Redness and discharge in right ear, swab positive for bacteria",RecordDate=D(-45),StaffId=2,PetId=1},
        new(){RecordId=5,Diagnosis="Seasonal allergy",ExamResults="Itchy skin, mild redness around the neck",RecordDate=D(-60),StaffId=2,PetId=5},
    };
    public static List<Treatment> Treatments = new()
    {
        new(){TreatmentNo=1,RecordId=2,Description="Anti-nausea & stomach protection",Dosage="1 tablet twice daily",Duration="7 days",MedicationId=7},
        new(){TreatmentNo=2,RecordId=2,Description="Bland diet and hydration plan",Dosage="-",Duration="5 days"},
        new(){TreatmentNo=1,RecordId=3,Description="Joint pain relief",Dosage="0.1 ml/kg once daily",Duration="14 days",MedicationId=2},
        new(){TreatmentNo=1,RecordId=4,Description="Ear drops and cleaning",Dosage="5 drops twice daily",Duration="10 days",MedicationId=8},
        new(){TreatmentNo=2,RecordId=4,Description="Oral antibiotic course",Dosage="250mg twice daily",Duration="10 days",MedicationId=1},
        new(){TreatmentNo=1,RecordId=5,Description="Allergy control",Dosage="5mg once daily",Duration="21 days",MedicationId=4},
    };

    public static List<VaccinationRecord> Vaccinations = new()
    {
        new(){VaccinationId=1,PetId=1,VaccineId=1,DateGiven=D(-3),NextDueDate=D(362)},
        new(){VaccinationId=2,PetId=1,VaccineId=2,DateGiven=D(-3),NextDueDate=D(27)},
        new(){VaccinationId=3,PetId=2,VaccineId=3,DateGiven=D(-200),NextDueDate=D(1)},
        new(){VaccinationId=4,PetId=2,VaccineId=1,DateGiven=D(-200),NextDueDate=D(165)},
        new(){VaccinationId=5,PetId=3,VaccineId=1,DateGiven=D(-120),NextDueDate=D(245)},
        new(){VaccinationId=6,PetId=3,VaccineId=4,DateGiven=D(-120),NextDueDate=D(-5)},
        new(){VaccinationId=7,PetId=5,VaccineId=3,DateGiven=D(-90),NextDueDate=D(275)},
        new(){VaccinationId=8,PetId=7,VaccineId=2,DateGiven=D(-400),NextDueDate=D(-35)},
    };

    public static List<Location> Locations = new()
    {
        new(){LocationId=1,Name="Zewail City Gate 2",Address="6th of October City, Giza",Coordinates="30.0235, 30.9800",LocationType="Street"},
        new(){LocationId=2,Name="Dokki Public Garden",Address="Tahrir St, Dokki, Giza",Coordinates="30.0386, 31.2120",LocationType="Park"},
        new(){LocationId=3,Name="Sheikh Zayed Mall",Address="Sheikh Zayed City, Giza",Coordinates="30.0170, 30.9720",LocationType="Shopping Center"},
        new(){LocationId=4,Name="Maadi Corniche",Address="Corniche El Nile, Maadi, Cairo",Coordinates="29.9602, 31.2569",LocationType="Street"},
        new(){LocationId=5,Name="Mohandessin Metro Station",Address="Mohandessin, Giza",Coordinates="30.0561, 31.2000",LocationType="Public Transport"},
    };
    public static Location LocationById(int id) => Locations.First(l => l.LocationId == id);

    public static List<LostFoundReport> Reports = new()
    {
        new(){ReportId=1,ReportType="Lost",PetName="Rex",Species="Dog",Description="Brown Labrador with a red collar, very friendly. Last seen near the gate.",ReportDate=D(-4),Status="Open",UserId=1,LocationId=1},
        new(){ReportId=2,ReportType="Found",PetName="Unknown",Species="Dog",Description="Brown dog with a red collar found wandering in the garden, calm and friendly.",ReportDate=D(-3),Status="Matched",UserId=2,LocationId=2},
        new(){ReportId=3,ReportType="Lost",PetName="Tiger",Species="Cat",Description="Orange tabby, white paws, microchipped.",ReportDate=D(-9),Status="Open",UserId=3,LocationId=3},
        new(){ReportId=4,ReportType="Found",PetName="Unknown",Species="Cat",Description="Orange cat with white paws, seems to be a house pet.",ReportDate=D(-2),Status="Open",UserId=4,LocationId=4},
        new(){ReportId=5,ReportType="Lost",PetName="Kiwi",Species="Bird",Description="Green parakeet escaped through a window.",ReportDate=D(-15),Status="Closed",UserId=1,LocationId=5},
        new(){ReportId=6,ReportType="Found",PetName="Unknown",Species="Rabbit",Description="White rabbit with black ears found near the metro entrance.",ReportDate=D(-1),Status="Open",UserId=3,LocationId=5},
        new(){ReportId=7,ReportType="Lost",PetName="Shadow",Species="Cat",Description="All-black cat, green eyes, shy.",ReportDate=D(-6),Status="Under Review",UserId=1,LocationId=2},
    };
    public static List<PetMatch> Matches = new()
    {
        new(){MatchId=1,MatchScore=92,MatchDate=D(-2),Status="Confirmed",LostReportId=1,FoundReportId=2},
        new(){MatchId=2,MatchScore=85,MatchDate=D(-1),Status="Pending",LostReportId=3,FoundReportId=4},
        new(){MatchId=3,MatchScore=41,MatchDate=D(-1),Status="Rejected",LostReportId=7,FoundReportId=4},
        new(){MatchId=4,MatchScore=63,MatchDate=Today,Status="Pending",LostReportId=7,FoundReportId=6},
    };
    public static LostFoundReport ReportById(int id) => Reports.First(r => r.ReportId == id);

    public static List<Publication> Publications = new()
    {
        new(){PublicationId=1,Title="Early Detection of Hip Dysplasia in Large-Breed Dogs",Authors="O. Khaled, L. Nabil",Journal="Journal of Veterinary Orthopedics",Year=2024,Summary="Evaluates a low-cost screening protocol that detects hip dysplasia months earlier than routine exams."},
        new(){PublicationId=2,Title="Microchip-Based Reunification of Lost Pets in Urban Egypt",Authors="L. Nabil, H. Mostafa",Journal="Middle East Animal Welfare Review",Year=2023,Summary="Analyzes reunification rates among microchipped and non-microchipped pets reported lost in Greater Cairo."},
        new(){PublicationId=3,Title="Vaccination Compliance and Reminder Systems",Authors="O. Khaled",Journal="Veterinary Public Health Quarterly",Year=2023,Summary="Shows how automated reminders improve on-time vaccination rates by 38% in small clinics."},
        new(){PublicationId=4,Title="Feline Dermatology: Common Allergic Presentations",Authors="L. Nabil",Journal="Small Animal Dermatology Today",Year=2022,Summary="A review of the most common allergic skin conditions seen in cats and recommended treatment plans."},
        new(){PublicationId=5,Title="Care of Exotic Birds in Home Environments",Authors="Y. Ali",Journal="Exotic Pet Medicine",Year=2021,Summary="Guidelines on nutrition, housing and early signs of illness in companion birds."},
    };

    public static List<ServiceInfo> Services = new()
    {
        new(){Name="General Check-up",Icon="bi-heart-pulse",Description="Full physical exam, weight and health assessment for your pet.",Price="From 250 EGP"},
        new(){Name="Vaccination",Icon="bi-shield-plus",Description="Core and optional vaccines with automatic reminders for the next dose.",Price="From 200 EGP"},
        new(){Name="Emergency Care",Icon="bi-hospital",Description="Priority handling for urgent cases during working hours.",Price="From 500 EGP"},
        new(){Name="Surgery",Icon="bi-bandaid",Description="Routine and specialized surgery with post-operative follow-up.",Price="Quote on request"},
        new(){Name="Dermatology",Icon="bi-droplet",Description="Diagnosis and treatment of skin and coat problems.",Price="From 300 EGP"},
        new(){Name="Dental Care",Icon="bi-emoji-smile",Description="Dental cleaning, extractions and oral health checks.",Price="From 350 EGP"},
    };
    public static List<(string Day, string Hours)> ClinicHours = new()
    {
        ("Saturday","10:00 - 16:00"),("Sunday","09:00 - 18:00"),("Monday","09:00 - 18:00"),("Tuesday","09:00 - 18:00"),
        ("Wednesday","09:00 - 18:00"),("Thursday","09:00 - 18:00"),("Friday","09:00 - 13:00")
    };
    public static List<StockLog> StockLogs = new()
    {
        new(){Date=D(-1),Item="Meloxicam 1.5mg/ml",Kind="Medication",Change=-4,By="Tarek Ibrahim"},
        new(){Date=D(-2),Item="Rabies",Kind="Vaccine",Change=+30,By="Tarek Ibrahim"},
        new(){Date=D(-4),Item="Amoxicillin 250mg",Kind="Medication",Change=+50,By="Tarek Ibrahim"},
        new(){Date=D(-6),Item="FVRCP",Kind="Vaccine",Change=-3,By="Tarek Ibrahim"},
        new(){Date=D(-8),Item="Metronidazole",Kind="Medication",Change=-10,By="Tarek Ibrahim"},
    };

    // ---- helpers ----
    public static string StaffName(int id) => StaffById(id).Name;
    public static string OwnerName(int id) => UserName(id);
    public static string MedName(int? id) => id == null ? "-" : Medications.First(m => m.MedicationId == id).Name;
    public static List<(string Role, string Email, string Dest)> DemoLogins = new()
    {
        ("Pet Owner","owner@petcare.com","/Owner/Dashboard"),("Veterinarian","vet@petcare.com","/Vet/Dashboard"),
        ("Receptionist","reception@petcare.com","/Reception/Dashboard"),("Inventory Staff","inventory@petcare.com","/Inventory/Dashboard"),
        ("Admin","admin@petcare.com","/Admin/Dashboard")
    };
}
