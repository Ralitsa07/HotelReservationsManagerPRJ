using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelReservationsManager.Models;

namespace HotelReservationsManager.Pages_Reservations
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly HotelReservationsManagerContext _context;

        public EditModel(HotelReservationsManagerContext context)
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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.ReservationClients)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            Reservation = reservation;
            SelectedClientIds = reservation.ReservationClients.Select(rc => rc.ClientId).ToList();

            await LoadSelectionsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Read all form values manually to avoid DateOnly binding issues
            if (!int.TryParse(Request.Form["Reservation.Id"], out int reservationId) || reservationId == 0)
                return NotFound();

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

            if (!DateOnly.TryParse(Request.Form["Reservation.CheckInDate"], out DateOnly checkIn))
            {
                ModelState.AddModelError(string.Empty, "Invalid check-in date.");
                await LoadSelectionsAsync();
                return Page();
            }

            if (!DateOnly.TryParse(Request.Form["Reservation.CheckOutDate"], out DateOnly checkOut))
            {
                ModelState.AddModelError(string.Empty, "Invalid check-out date.");
                await LoadSelectionsAsync();
                return Page();
            }

            bool breakfastIncluded = Request.Form["Reservation.BreakfastIncluded"].Contains("true");
            bool allInclusive = Request.Form["Reservation.AllInclusive"].Contains("true");

            SelectedClientIds = Request.Form["SelectedClientIds"]
                .Select(x => int.TryParse(x, out var cid) ? cid : 0)
                .Where(cid => cid > 0)
                .ToList();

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
                r.Id != reservationId &&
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

            var existingReservation = await _context.Reservations
                .Include(r => r.ReservationClients)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (existingReservation == null)
                return NotFound();

            if (existingReservation.RoomId != roomId)
            {
                var oldRoom = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == existingReservation.RoomId);
                if (oldRoom != null)
                    oldRoom.IsFree = true;

                room.IsFree = false;
            }

            existingReservation.RoomId = roomId;
            existingReservation.UserId = userId;
            existingReservation.CheckInDate = checkIn;
            existingReservation.CheckOutDate = checkOut;
            existingReservation.BreakfastIncluded = breakfastIncluded;
            existingReservation.AllInclusive = allInclusive;
            existingReservation.TotalAmount = total;

            var oldClients = await _context.ReservationClients
                .Where(rc => rc.ReservationId == reservationId)
                .ToListAsync();
            _context.ReservationClients.RemoveRange(oldClients);
            await _context.SaveChangesAsync();

            foreach (var clientId in SelectedClientIds.Distinct())
            {
                _context.ReservationClients.Add(new ReservationClient
                {
                    ReservationId = reservationId,
                    ClientId = clientId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        private async Task LoadSelectionsAsync()
        {
            RoomOptions = new SelectList(
                await _context.Rooms.OrderBy(r => r.Number).ToListAsync(),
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
