#region Usings

using LiveRoom.Data.Entities;
using System.ComponentModel.DataAnnotations;

#endregion

namespace LiveRoom.Core.DTOs.Room
{
    public class UpdateRoomDto : IValidatableObject
    {
        public Guid RoomId { get; set; }

        [Required(ErrorMessage = "نام اتاق الزامی است.")]
        [StringLength(80, MinimumLength = 3,
            ErrorMessage = "نام اتاق باید بین ۳ تا ۸۰ کاراکتر باشد.")]
        [Display(Name = "نام اتاق")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "توضیحات")]
        public string? Description { get; set; }

        [Display(Name = "نوع دسترسی")] public RoomAccessType AccessType { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100)]
        [Display(Name = "رمز جدید اتاق")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار رمز جدید")]
        public string? ConfirmNewPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Enum.IsDefined(typeof(RoomAccessType), AccessType))
            {
                yield return new ValidationResult(
                    "نوع دسترسی اتاق معتبر نیست.",
                    new[] { nameof(AccessType) });

                yield break;
            }

            var hasPassword = !string.IsNullOrWhiteSpace(NewPassword);
            var hasConfirmation = !string.IsNullOrWhiteSpace(ConfirmNewPassword);

            if (AccessType == RoomAccessType.Public)
            {
                if (hasPassword || hasConfirmation)
                {
                    yield return new ValidationResult(
                        "برای اتاق عمومی نمی‌توان رمز تعیین کرد.",
                        new[] { nameof(NewPassword) });
                }

                yield break;
            }

            if (hasPassword || hasConfirmation)
            {
                if (!hasPassword || !hasConfirmation)
                {
                    yield return new ValidationResult(
                        "برای تغییر رمز، هر دو فیلد رمز جدید و تکرار آن را پر کنید.",
                        new[] { nameof(NewPassword), nameof(ConfirmNewPassword) });
                }
                else if (NewPassword!.Length < 8)
                {
                    yield return new ValidationResult(
                        "رمز اتاق باید حداقل ۸ کاراکتر داشته باشد.",
                        new[] { nameof(NewPassword) });
                }
                else if (NewPassword != ConfirmNewPassword)
                {
                    yield return new ValidationResult(
                        "رمز جدید و تکرار آن یکسان نیستند.",
                        new[] { nameof(ConfirmNewPassword) });
                }
            }
        }
    }
}
