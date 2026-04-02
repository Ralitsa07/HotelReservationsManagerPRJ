using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;

namespace HotelReservationsManager.Pages_Rooms
{
    /// <summary>
    /// Displays a paginated and filterable list of hotel rooms.
    /// Supports filtering by capacity, room type, and availability.
    /// All authenticated users can view rooms; only admins can create/edit/delete.
    /// </summary>
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly HotelReservationsManagerContext _context;

        public IndexModel(HotelReservationsManagerContext context)
        {
            _context = context;
        }

        public IList<Room> Room { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? FilterCapacity { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? FilterType { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? FilterAvailability { get; set; } 

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 10;

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public List<string> RoomTypes { get; set; } = new();

        public async Task OnGetAsync()
        {
            if (PageSize != 10 && PageSize != 25 && PageSize != 50)
                PageSize = 10;

            RoomTypes = await _context.Rooms
                .Select(r => r.Type)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            var query = _context.Rooms.AsQueryable();

            if (FilterCapacity.HasValue && FilterCapacity.Value > 0)
                query = query.Where(r => r.Capacity >= FilterCapacity.Value);

            if (!string.IsNullOrWhiteSpace(FilterType))
                query = query.Where(r => r.Type == FilterType);

            if (FilterAvailability == "free")
                query = query.Where(r => r.IsFree);
            else if (FilterAvailability == "occupied")
                query = query.Where(r => !r.IsFree);

            TotalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Room = await query
                .OrderBy(r => r.Number)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}