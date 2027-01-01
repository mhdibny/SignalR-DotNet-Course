#region Usings

using LiveRoom.Data.Entities;
using System.ComponentModel.DataAnnotations;

#endregion

namespace LiveRoom.Core.DTOs.Room
{
    public class CreateRoomDto : IValidatableObject
    {
        [Required(ErrorMessage = "نام اتاق الزامی است.")]
        [StringLength(80, MinimumLength = 3,
            ErrorMessage = "نام اتاق باید بین ۳ تا ۸۰ کاراکتر باشد.")]
        [Display(Name = "نام اتاق")]
        public string Name { get; set; } = string.Empty;


        [StringLength(500,
            ErrorMessage = "توضیحات اتاق نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        [Display(Name = "توضیحات")]
        public string? Description { get; set; }


        [Display(Name = "نوع دسترسی")]
        public RoomAccessType AccessType { get; set; }
            = RoomAccessType.Public;


        [DataType(DataType.Password)]
        [StringLength(100)]
        [Display(Name = "رمز اتاق")]
        public string? Password { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "تکرار رمز اتاق")]
        public string? ConfirmPassword { get; set; }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enum.IsDefined(typeof(RoomAccessType), AccessType))
            {
                yield return new ValidationResult(
                    "نوع دسترسی اتاق معتبر نیست.",
                    new[] { nameof(AccessType) });

                yield break;
            }

            if (AccessType == RoomAccessType.PasswordProtected)
            {
                if (string.IsNullOrWhiteSpace(Password))
                {
                    yield return new ValidationResult(
                        "برای اتاق خصوصی باید رمز عبور تعیین کنید.",
                        new[] { nameof(Password) });
                }
                else if (Password.Length < 8)
                {
                    yield return new ValidationResult(
                        "رمز اتاق باید حداقل ۸ کاراکتر داشته باشد.",
                        new[] { nameof(Password) });
                }

                if (string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    yield return new ValidationResult(
                        "تکرار رمز اتاق الزامی است.",
                        new[] { nameof(ConfirmPassword) });
                }
                else if (Password != ConfirmPassword)
                {
                    yield return new ValidationResult(
                        "رمز عبور و تکرار آن یکسان نیستند.",
                        new[] { nameof(ConfirmPassword) });
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(Password) || 
                    !string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    yield return new ValidationResult(
                        "برای اتاق عمومی نیازی به رمز عبور نیست.",
                        new[] { nameof(Password), nameof(ConfirmPassword) });
                }
            }
        }
    }
}
