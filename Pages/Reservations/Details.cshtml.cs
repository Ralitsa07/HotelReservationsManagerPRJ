using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;

namespace HotelReservationsManager.Pages_Reservations
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly HotelReservationsManagerContext _context;

        public DetailsModel(HotelReservationsManagerContext context)
        {
            _context = context;
        }

        public Reservation Reservation { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.User)
                .Include(r => r.ReservationClients)
                    .ThenInclude(rc => rc.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            Reservation = reservation;
            return Page();
        }
    }
}