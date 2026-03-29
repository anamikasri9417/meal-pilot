using System.ComponentModel.DataAnnotations;

namespace MealPilot.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Employee code is required.")]
    [Display(Name = "Employee code")]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
