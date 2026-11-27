using EquipmentLoan.Models;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoan.Controllers;

public class BorrowersController : Controller
{
    // GET: แสดงฟอร์มว่าง
    [HttpGet]
    public IActionResult Register() => View(new Borrower());

    // POST: รับข้อมูลจากฟอร์ม
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(Borrower model)
    {
        if (!ModelState.IsValid)
            return View(model); // ส่งกลับพร้อมข้อความแจ้งเตือน

       
        return RedirectToAction(nameof(Success), new { name = model.FullName });
    }

    public IActionResult Success(string name)
    {
        ViewData["Name"] = name;
        return View();
    }
}