using EquipmentLoan.Models;
using EquipmentLoan.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoan.Controllers;

public class EmployeeController : Controller
{
    private static readonly List<Employee> _employees = new()
{
    new Employee { Id = 1, EmployeeCode = "EMP001", FullName = "สมชาย ใจดี", Department = "เทคโนโลยีสารสนเทศ", Position = "เจ้าหน้าที่ดูแลระบบ", IsActive = true },
    new Employee { Id = 2, EmployeeCode = "EMP002", FullName = "สมหญิง รักเรียน", Department = "พัสดุและครุภัณฑ์", Position = "นักวิชาการพัสดุ", IsActive = true },
    new Employee { Id = 3, EmployeeCode = "EMP003", FullName = "สมหมาย ขยันยิ่ง", Department = "โสตทัศนศึกษา", Position = "ช่างเทคนิค", IsActive = false },
    new Employee { Id = 4, EmployeeCode = "EMP004", FullName = "สมศรี มีสุข", Department = "เทคโนโลยีสารสนเทศ", Position = "นักวิชาการคอมพิวเตอร์", IsActive = true },
    new Employee { Id = 5, EmployeeCode = "EMP005", FullName = "สมปอง มั่นคง", Department = "บริหารทั่วไป", Position = "เจ้าหน้าที่ธุรการ", IsActive = true },
    new Employee { Id = 6, EmployeeCode = "EMP006", FullName = "สมคิด จิตงาม", Department = "การเงินและบัญชี", Position = "นักวิชาการเงินและบัญชี", IsActive = true },
    new Employee { Id = 7, EmployeeCode = "EMP007", FullName = "สมบัติ ยั่งยืน", Department = "ซ่อมบำรุง", Position = "วิศวกรไฟฟ้า", IsActive = false },
    new Employee { Id = 8, EmployeeCode = "EMP008", FullName = "สมพร อารี", Department = "บริการวิชาการ", Position = "เจ้าหน้าที่ประสานงาน", IsActive = true }
};

    // GET: /Employee หรือ /Employee/Index
    public IActionResult Index()
    {
        ViewData["Title"] = "รายชื่อพนักงาน";
        var vm = new EmployeeListViewModel
        {
            Items = _employees
        };
        return View(vm);
    }
}
