// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace SignalRChatRoom.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty] public InputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است.")]
            [Display(Name = "نام کاربری")]
            public string UserName { get; set; } = "";

            [Required(ErrorMessage = "وارد کردن رمز عبور الزامی است.")]
            [DataType(DataType.Password)]
            [Display(Name = "رمز عبور")]
            public string Password { get; set; } = "";

            [Display(Name = "من را به خاطر بسپار")]
            public bool RememberMe { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _signInManager.PasswordSignInAsync(
                Input.UserName,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                return LocalRedirect(ReturnUrl ?? "/");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "حساب کاربری شما موقتاً قفل شده است."
                );

                return Page();
            }

            ModelState.AddModelError(
                string.Empty,
                "نام کاربری یا رمز عبور اشتباه است."
            );

            return Page();
        }
    }
}
