// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace SignalRChatRoom.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است.")]
            [Display(Name = "نام کاربری")]
            public string UserName { get; set; } = "";

            [Required(ErrorMessage = "وارد کردن رمز عبور الزامی است.")]
            [DataType(DataType.Password)]
            [StringLength(
                100,
                MinimumLength = 6,
                ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد."
            )]
            [Display(Name = "رمز عبور")]
            public string Password { get; set; } = "";

            [Required(ErrorMessage = "تکرار رمز عبور الزامی است.")]
            [DataType(DataType.Password)]
            [Compare(
                nameof(Password),
                ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند."
            )]
            [Display(Name = "تکرار رمز عبور")]
            public string ConfirmPassword { get; set; } = "";
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = new IdentityUser
            {
                UserName = Input.UserName
            };

            var result = await _userManager.CreateAsync(
                user,
                Input.Password
            );

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(
                    user,
                    isPersistent: false
                );

                return LocalRedirect(ReturnUrl ?? "/");
            }

            foreach (var error in result.Errors)
            {
                if (error.Code == "DuplicateUserName")
                {
                    ModelState.AddModelError(
                        "Input.UserName",
                        "این نام کاربری قبلاً استفاده شده است."
                    );
                }
                else
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }
            }

            return Page();
        }
    }
}
