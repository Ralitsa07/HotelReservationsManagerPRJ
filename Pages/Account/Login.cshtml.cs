using HotelReservationsManager.Models;
using HotelReservationsManager.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly HotelReservationsManagerContext _context;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            HotelReservationsManagerContext context)
        {
            _signInManager = signInManager;
            _context = context;
        }

        [BindProperty]
        public LoginViewModel Input { get; set; }

        public async Task OnGetAsync()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var employee = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == Input.Email);

            if (employee == null)
            {
                ModelState.AddModelError(string.Empty, "This employee does not exist in the hotel system.");
                return Page();
            }

            if (!employee.IsActive || employee.ReleaseDate != null)
            {
                ModelState.AddModelError(string.Empty, "This account is inactive.");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                Input.Email,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToPage("/Index");

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }
    }
}