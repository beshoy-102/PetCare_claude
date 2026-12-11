namespace PetCare.Web.Data;
public static class Ui
{
    public static string Badge(string s) => s switch
    {
        "Confirmed" or "Completed" or "Resolved" or "Matched" or "Active" or "Available" or "Closed" => "text-bg-success",
        "Pending" or "Under Review" or "Open" or "Low" or "Near Expiry" => "text-bg-warning",
        "Checked-in" or "In Progress" or "Lost" or "Found" => "text-bg-info",
        "Cancelled" or "Rejected" or "Expired" or "Emergency" or "Inactive" or "Out" => "text-bg-danger",
        _ => "text-bg-secondary"
    };
    public static string Fmt(DateTime d) => d.ToString("ddd, dd MMM yyyy");
    public static string FmtT(DateTime d) => d.ToString("dd MMM yyyy, hh:mm tt");
    public static string RoleLabel(string r) => r switch { "PetOwner" => "Pet Owner", "InventoryStaff" => "Inventory Staff", _ => r };
}
