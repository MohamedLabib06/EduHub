using System.ComponentModel.DataAnnotations;

namespace EduHub.Web.ViewModels.Account;

public class RegisterViewModel
{
    [Required(ErrorMessage = "الاسم الأول مطلوب"), StringLength(50)]
    [Display(Name = "الاسم الأول")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم العائلة مطلوب"), StringLength(50)]
    [Display(Name = "اسم العائلة")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "كلمتا المرور غير متطابقتين")]
    [Display(Name = "تأكيد كلمة المرور")]
    public string ConfirmPassword { get; set; } = string.Empty;

    // "Student" أو "Instructor" فقط - Admin ممنوع من الفورم
    [Required(ErrorMessage = "نوع الحساب مطلوب")]
    [RegularExpression("^(Student|Instructor)$", ErrorMessage = "نوع الحساب غير صالح")]
    [Display(Name = "نوع الحساب")]
    public string UserType { get; set; } = "Student";
}
