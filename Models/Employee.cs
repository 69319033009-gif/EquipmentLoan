namespace EquipmentLoan.Models;

public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Department { get; set; } = "";
    public string Position { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
