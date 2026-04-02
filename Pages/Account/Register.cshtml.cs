using HotelReservationsManager.Models;
using HotelReservationsManager.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly HotelReservationsManagerContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            HotelReservationsManagerContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [BindProperty]
        public RegisterViewModel Input { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var identityUser = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(identityUser, Input.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(identityUser, "User");

                var generatedEgn = await GenerateUniqueEgnAsync();

                var employeeUser = new User
                {
                    Username = Input.Email,
                    Password = Input.Password,
                    FirstName = "New",
                    MiddleName = null,
                    LastName = "User",
                    Egn = generatedEgn,
                    MobileNumber = null,
                    Email = Input.Email,
                    HireDate = DateOnly.FromDateTime(DateTime.Today),
                    IsActive = true,
                    ReleaseDate = null,
                    IsAdmin = false
                };

                _context.Users.Add(employeeUser);
                await _context.SaveChangesAsync();

                await _signInManager.SignInAsync(identityUser, isPersistent: false);
                return RedirectToPage("/Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        private async Task<string> GenerateUniqueEgnAsync()
        {
            var random = new Random();
            string egn;

            do
            {
                egn = random.Next(100000000, 999999999).ToString() + random.Next(0, 9).ToString();
            }
            while (await _context.Users.AnyAsync(u => u.Egn == egn));

            return egn;
        }
    }
}