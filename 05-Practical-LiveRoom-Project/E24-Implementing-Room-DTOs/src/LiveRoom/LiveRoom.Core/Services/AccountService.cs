#region Usings

using LiveRoom.Core.DTOs.Account;
using LiveRoom.Core.Interfaces;
using LiveRoom.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Identity.Client.NativeInterop;

#endregion

namespace LiveRoom.Core.Services
{
    public class AccountService : IAccountService
    {
        #region Constructor & Dependencies

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        #endregion

        public async Task<AccountResultDto> RegisterAsync(RegisterDto dto)
        {
            ApplicationUser user = new()
            {
                UserName = dto.UserName.Trim(),
                Email = dto.Email.Trim()
            };

            var identityResult = await _userManager.CreateAsync(user, dto.Password);
            if (identityResult.Succeeded is not true)
            {
                var errors = identityResult.Errors
                    .Select(MapIdentityError)
                    .ToList();

                return AccountResultDto.Failure(errors);
            }

            await _signInManager.SignInAsync(user, isPersistent: true);

            return AccountResultDto.Success();
        }

        public async Task<AccountResultDto> LoginAsync(LoginDto dto)
        {
            var signInResult = await _signInManager.PasswordSignInAsync(
                dto.UserName.Trim(),
                dto.Password,
                dto.RememberMe,
                true
            );

            if (signInResult.Succeeded is not true)
            {
                return AccountResultDto.Failure(new []{"نام کاربری یا رمز عبور شما اشتباه است."});
            }

            return AccountResultDto.Success();
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        private static string MapIdentityError(IdentityError error)
        {
            switch (error.Code)
            {
                case "DuplicateUserName":
                    return "این نام کاربری قبلاً ثبت شده است.";

                case "DuplicateEmail":
                    return "این ایمیل قبلاً ثبت شده است.";

                case "InvalidUserName":
                    return "نام کاربری واردشده معتبر نیست.";

                case "InvalidEmail":
                    return "ایمیل واردشده معتبر نیست.";

                case "PasswordTooShort":
                    return "رمز عبور کوتاه‌تر از حد مجاز است.";

                case "PasswordRequiresDigit":
                    return "رمز عبور باید حداقل شامل یک عدد باشد.";

                case "PasswordRequiresLower":
                    return "رمز عبور باید شامل حداقل یک حرف کوچک انگلیسی باشد.";

                case "PasswordRequiresUpper":
                    return "رمز عبور باید شامل حداقل یک حرف بزرگ انگلیسی باشد.";

                case "PasswordRequiresNonAlphanumeric":
                    return "رمز عبور باید شامل حداقل یک کاراکتر خاص باشد.";

                case "PasswordRequiresUniqueChars":
                    return "تعداد کاراکترهای متفاوت رمز عبور کافی نیست.";

                default:
                    return "ثبت‌نام انجام نشد. اطلاعات واردشده را بررسی کنید.";
            }

        }
    }
}
