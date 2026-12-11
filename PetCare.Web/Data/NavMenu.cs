namespace PetCare.Web.Data;
public record NavItem(string Label, string Icon, string Action, int? Id = null);
public static class NavMenu
{
    public static string RoleOf(string controller) => controller switch
    { "Owner" => "Pet Owner", "Vet" => "Veterinarian", "Reception" => "Receptionist", "Inventory" => "Inventory Staff", "Admin" => "Admin", _ => "" };
    public static string UserOf(string controller) => controller switch
    {
        "Owner" => "Sara Hassan", "Vet" => "Dr. Omar Khaled", "Reception" => "Huda Mostafa", "Inventory" => "Tarek Ibrahim", "Admin" => "System Admin", _ => ""
    };
    public static List<NavItem> For(string c) => c switch
    {
        "Owner" => new() {
            new("Dashboard","bi-speedometer2","Dashboard"), new("My Pets","bi-heart","MyPets"), new("Book Appointment","bi-calendar-plus","BookAppointment"),
            new("My Appointments","bi-calendar-check","MyAppointments"), new("Medical History","bi-clipboard2-pulse","MedicalHistory"),
            new("Vaccination Records","bi-shield-check","Vaccinations"), new("Lost & Found Reports","bi-search-heart","LostFoundReports"), new("My Profile","bi-person-circle","Profile") },
        "Vet" => new() {
            new("Dashboard","bi-speedometer2","Dashboard"), new("My Appointments","bi-calendar-check","Appointments"), new("Pet Medical Profile","bi-journal-medical","PetProfile"),
            new("Medical Records","bi-clipboard2-plus","RecordManagement"), new("Treatments & Prescriptions","bi-capsule","Treatments"),
            new("Vaccination Management","bi-shield-plus","Vaccination"), new("Medicine & Vaccine Availability","bi-box-seam","Availability"), new("My Schedule","bi-clock-history","Schedule") },
        "Reception" => new() {
            new("Dashboard","bi-speedometer2","Dashboard"), new("Appointment Management","bi-calendar-week","Appointments"), new("Emergency Requests","bi-exclamation-triangle","Emergency"),
            new("Owners & Pets Search","bi-search","Search"), new("Register Owner / Pet","bi-person-plus","Register"), new("Check-in & Status","bi-box-arrow-in-right","CheckIn"), new("Staff Availability","bi-people","StaffAvailability") },
        "Inventory" => new() {
            new("Dashboard","bi-speedometer2","Dashboard"), new("Medication Management","bi-capsule-pill","Medications"), new("Vaccine Management","bi-eyedropper","Vaccines"),
            new("Stock Management","bi-boxes","Stock"), new("Low Stock & Expiry Alerts","bi-bell","Alerts") },
        "Admin" => new() {
            new("Dashboard","bi-speedometer2","Dashboard"), new("User Management","bi-people","Users"), new("Staff Management","bi-person-badge","Staff"),
            new("Staff Specializations","bi-award","Specializations"), new("Staff Schedules","bi-calendar3","Schedules"), new("Services & Working Hours","bi-gear","ServicesHours"),
            new("Appointment Oversight","bi-calendar-check","Appointments"), new("Inventory Oversight","bi-box-seam","Inventory"), new("Research Publications","bi-journal-text","Publications"),
            new("Lost & Found Moderation","bi-flag","LostFound"), new("Pet Matches","bi-link-45deg","Matches"), new("Reports & Statistics","bi-bar-chart-line","Reports") },
        _ => new()
    };
}
