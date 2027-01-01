using System.ComponentModel.DataAnnotations;

namespace LiveRoom.Core.DTOs.Room
{
    public class JoinRoomDto
    {
        [Required(ErrorMessage = "توکن ورود به اتاق الزامی است.")]
        [StringLength(22, MinimumLength = 22,
            ErrorMessage = "توکن ورود معتبر نیست.")]
        [RegularExpression(
            "^[A-Za-z0-9_-]{22}$",
            ErrorMessage = "فرمت توکن ورود معتبر نیست.")]
        public string Token { get; set; } = string.Empty;


        [DataType(DataType.Password)]
        [StringLength(100,
            ErrorMessage = "رمز اتاق نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string? Password { get; set; }
    }

}
