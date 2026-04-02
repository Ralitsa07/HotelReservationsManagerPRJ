using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;

namespace HotelReservationsManager.Pages_Reservations
{
    /// <summary>
    /// Handles creation of a new reservation.
    /// </summary>
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly HotelReservationsManagerContext _context;

        public CreateModel(HotelReservationsManagerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reservation Reservation { get; set; } = default!;

        [BindProperty]
        public List<int> SelectedClientIds { get; set; } = new();

        public SelectList RoomOptions { get; set; } = default!;
        public SelectList UserOptions { get; set; } = default!;
        public List<SelectListItem> ClientOptions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadSelectionsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Read client checkboxes manually from form
            SelectedClientIds = Request.Form["SelectedClientIds"]
                .Select(x => int.TryParse(x, out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();

            // Read dates manually to bypass DateOnly binding issues
            DateOnly checkIn = default;
            DateOnly checkOut = default;

            if (DateOnly.TryParse(Request.Form["Reservation.CheckInDate"], out var parsedIn))
                checkIn = parsedIn;
            else
            {
                ModelState.AddModelError("Reservation.CheckInDate", "Invalid check-in date.");
                await LoadSelectionsAsync();
                return Page();
            }

            if (DateOnly.TryParse(Request.Form["Reservation.CheckOutDate"], out var parsedOut))
                checkOut = parsedOut;
            else
            {
                ModelState.AddModelError("Reservation.CheckOutDate", "Invalid check-out date.");
                await LoadSelectionsAsync();
                return Page();
            }

            // Read room and user IDs
            if (!int.TryParse(Request.Form["Reservation.RoomId"], out int roomId) || roomId == 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a room.");
                await LoadSelectionsAsync();
                return Page();
            }

            if (!int.TryParse(Request.Form["Reservation.UserId"], out int userId) || userId == 0)
            {
                ModelState.AddModelError(string.Empty, "Please select an employee.");
                await LoadSelectionsAsync();
                return Page();
            }

            bool breakfastIncluded = Request.Form["Reservation.BreakfastIncluded"].Contains("true");
            bool allInclusive = Request.Form["Reservation.AllInclusive"].Contains("true");

            // Validations
            if (checkOut <= checkIn)
            {
                ModelState.AddModelError(string.Empty, "Check-out date must be after check-in date.");
                await LoadSelectionsAsync();
                return Page();
            }

            if (!SelectedClientIds.Any())
            {
                ModelState.AddModelError(string.Empty, "Please select at least one client.");
                await LoadSelectionsAsync();
                return Page();
            }

            bool isRoomBusy = await _context.Reservations.AnyAsync(r =>
                r.RoomId == roomId &&
                checkIn < r.CheckOutDate &&
                checkOut > r.CheckInDate);

            if (isRoomBusy)
            {
                ModelState.AddModelError(string.Empty, "The selected room is not available for the chosen dates.");
                await LoadSelectionsAsync();
                return Page();
            }

            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == roomId);
            if (room == null)
            {
                ModelState.AddModelError(string.Empty, "Selected room was not found.");
                await LoadSelectionsAsync();
                return Page();
            }

            var selectedClients = await _context.Clients
                .Where(c => SelectedClientIds.Contains(c.Id))
                .ToListAsync();

            if (!selectedClients.Any())
            {
                ModelState.AddModelError(string.Empty, "Selected clients were not found.");
                await LoadSelectionsAsync();
                return Page();
            }

            if (selectedClients.Count > room.Capacity)
            {
                ModelState.AddModelError(string.Empty, $"Room capacity is {room.Capacity} but {selectedClients.Count} clients were selected.");
                await LoadSelectionsAsync();
                return Page();
            }

            // Calculate total
            int nights = checkOut.DayNumber - checkIn.DayNumber;
            int adultsCount = selectedClients.Count(c => c.IsAdult);
            int childrenCount = selectedClients.Count(c => !c.IsAdult);

            decimal total = 0;
            total += adultsCount * room.PriceAdult * nights;
            total += childrenCount * room.PriceKid * nights;

            if (breakfastIncluded)
                total += selectedClients.Count * 15 * nights;

            if (allInclusive)
                total += selectedClients.Count * 40 * nights;

            // Mark room as occupied
            room.IsFree = false;

            // Save reservation
            var reservation = new Reservation
            {
                RoomId = roomId,
                UserId = userId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                BreakfastIncluded = breakfastIncluded,
                AllInclusive = allInclusive,
                TotalAmount = total
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // Link clients
            foreach (var clientId in SelectedClientIds.Distinct())
            {
                _context.ReservationClients.Add(new ReservationClient
                {
                    ReservationId = reservation.Id,
                    ClientId = clientId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadSelectionsAsync()
        {
            RoomOptions = new SelectList(
                await _context.Rooms.Where(r => r.IsFree).OrderBy(r => r.Number).ToListAsync(),
                "Id", "Number");

            UserOptions = new SelectList(
                await _context.Users.Where(u => u.IsActive).OrderBy(u => u.Username).ToListAsync(),
                "Id", "Username");

            ClientOptions = await _context.Clients
                .OrderBy(c => c.LastName)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.FirstName + " " + c.LastName + (c.IsAdult ? "" : " (child)"),
                    Selected = SelectedClientIds.Contains(c.Id)
                })
                .ToListAsync();
        }
    }
}
