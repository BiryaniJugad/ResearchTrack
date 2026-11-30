using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResearchTrack.Models;

namespace ResearchTrack.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly UserManager<ApplicationUser> _users;

        public LoginModel(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users)
        {
            _signIn = signIn;
            _users = users;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public class LoginInput
        {
            [Required, EmailAddress]
            public string Email { get; set; } = "";

            [Required, DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [Display(Name = "Remember me")]
            public bool RememberMe { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var result = await _signIn.PasswordSignInAsync(
                Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                    return LocalRedirect(ReturnUrl);

                // Staff and administrators go to the masterfile, students to the home page
                var user = await _users.FindByEmailAsync(Input.Email);
                if (user != null &&
                    (await _users.IsInRoleAsync(user, AppRoles.Staff) ||
                     await _users.IsInRoleAsync(user, AppRoles.Admin)))
                {
                    return RedirectToPage("/ResearchGroupPages/Index");
                }
                return LocalRedirect("~/");
            }

            ModelState.AddModelError(string.Empty,
                result.IsLockedOut
                    ? "This account is locked for a few minutes after too many failed attempts."
                    : "Invalid email or password.");
            return Page();
        }
    }
}
