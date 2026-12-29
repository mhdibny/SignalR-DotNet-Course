using System.ComponentModel.DataAnnotations;

namespace LiveRoom.Core.DTOs.Account
{
    public class LoginDto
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

       
        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [DataType(DataType.Password)]
        [StringLength(100,
            MinimumLength = 5,
            ErrorMessage = "{0} نمیتواند کمتر از 3 و یا بیشتر از 30 کاراکتر باشد.")]
        public string Password { get; set; } = string.Empty;


        [Display(Name = "مرا به خاطر  به پسپار")]
        public bool RememberMe { get; set; }
    }
}
