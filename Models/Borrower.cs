using System.ComponentModel.DataAnnotations;

namespace EquipmentLoan.Models;

public class Borrower
{
    public int Id { get; set; }

    [Display(Name = "รหัสนักศึกษา")]
    [Required(ErrorMessage = "กรุณากรอก{0}")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "{0}ต้องเป็นตัวเลข 11 หลัก")]
    public string StudentCode { get; set; } = "";

    [Display(Name = "ชื่อ–สกุล")]
    [Required(ErrorMessage = "กรุณากรอก{0}")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0}ต้องมี {2}–{1} ตัวอักษร")]
    public string FullName { get; set; } = "";

    [Display(Name = "อีเมล")]
    [Required(ErrorMessage = "กรุณากรอก{0}")]
    [EmailAddress(ErrorMessage = "รูปแบบ{0}ไม่ถูกต้อง")]
    public string Email { get; set; } = "";

    [Display(Name = "เบอร์โทรศัพท์")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "{0}ต้องขึ้นต้นด้วย 0 และมี 10 หลัก")]
    public string? Phone { get; set; }
}
