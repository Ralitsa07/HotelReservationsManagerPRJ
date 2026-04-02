using HotelReservationsManager.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelReservationsManager.ViewModels
{
    public class ReservationCreateViewModel
    {
        public Reservation Reservation { get; set; } = new Reservation();

        [Required(ErrorMessage = "Please select at least one client.")]
        public List<int> SelectedClientIds { get; set; } = new();

        public List<SelectListItem> RoomOptions { get; set; } = new();
        public List<SelectListItem> UserOptions { get; set; } = new();
        public List<SelectListItem> ClientOptions { get; set; } = new();
    }
}