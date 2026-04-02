using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;

namespace HotelReservationsManager.Pages_Clients
{
    /// <summary>
    /// Shows client details and a paginated list of all reservations made by this client.
    /// </summary>
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly HotelReservationsManagerContext _context;

        public DetailsModel(HotelReservationsManagerContext context)
        {
            _context = context;
        }

        public Client Client { get; set; } = default!;

        public IList<Reservation> Reservations { get; set; } = new List<Reservation>();

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 10;

        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var client = await _context.Clients.FirstOrDefaultAsync(m => m.Id == id);
            if (client == null)
                return NotFound();

            Client = client;

            if (PageSize != 10 && PageSize != 25 && PageSize != 50)
                PageSize = 10;

            var query = _context.ReservationClients
                .Where(rc => rc.ClientId == id)
                .Select(rc => rc.Reservation)
                .Include(r => r.Room)
                .Include(r => r.User)
                .OrderByDescending(r => r.CheckInDate);

            TotalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Reservations = await query
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return Page();
        }
    }
}