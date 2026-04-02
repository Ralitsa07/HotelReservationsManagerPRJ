using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace HotelReservationsManager.Pages_ReservationClients
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly HotelReservationsManager.Models.HotelReservationsManagerContext _context;

        public DetailsModel(HotelReservationsManager.Models.HotelReservationsManagerContext context)
        {
            _context = context;
        }

        public ReservationClient ReservationClient { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservationclient = await _context.ReservationClients.FirstOrDefaultAsync(m => m.Id == id);
            if (reservationclient == null)
            {
                return NotFound();
            }
            else
            {
                ReservationClient = reservationclient;
            }
            return Page();
        }
    }
}
