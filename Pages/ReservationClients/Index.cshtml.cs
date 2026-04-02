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
    public class IndexModel : PageModel
    {
        private readonly HotelReservationsManager.Models.HotelReservationsManagerContext _context;

        public IndexModel(HotelReservationsManager.Models.HotelReservationsManagerContext context)
        {
            _context = context;
        }

        public IList<ReservationClient> ReservationClient { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ReservationClient = await _context.ReservationClients
                .Include(r => r.Client)
                .Include(r => r.Reservation).ToListAsync();
        }
    }
}
