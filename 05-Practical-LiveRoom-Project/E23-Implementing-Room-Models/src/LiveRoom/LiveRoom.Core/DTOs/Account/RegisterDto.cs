using System.ComponentModel.DataAnnotations;

namespace LiveRoom.Core.DTOs.Account
{
    public class RegisterDto
    {
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [StringLength(30, 
            MinimumLength = 3,
            ErrorMessage = "{0} نمیتواند کمتر از 3 و یا بیشتر از 30 کاراکتر باشد.")]
        [RegularExpression(
            @"^[a-zA-Z0-9._-]+$",
            ErrorMessage = "{0} فقط می‌تواند شامل حروف انگلیسی، اعداد، نقطه، خط تیره و زیرخط باشد.")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [EmailAddress(ErrorMessage = "{0} را درست وارد کنید.")]
        [StringLength(256,
            ErrorMessage = "{0} نمیتواند کمتر از 3 و یا بیشتر از 30 کاراکتر باشد.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [DataType(DataType.Password)]
        [StringLength(100,
            MinimumLength = 5,
            ErrorMessage = "{0} نمیتواند کمتر از 3 و یا بیشتر از 30 کاراکتر باشد.")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "تکرار رمز عبور")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن باید باهم برابر باشند.")]
        [StringLength(100,
            MinimumLength = 5,
            ErrorMessage = "{0} نمیتواند کمتر از 3 و یا بیشتر از 30 کاراکتر باشد.")]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
