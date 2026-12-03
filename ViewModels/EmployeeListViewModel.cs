using EquipmentLoan.Models;

namespace EquipmentLoan.ViewModels;

public class EmployeeListViewModel
{
    public List<Employee> Items { get; set; } = new();
    public int ActiveCount => Items.Count(e => e.IsActive);
    public int InactiveCount => Items.Count(e => !e.IsActive);
}
