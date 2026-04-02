using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents a hotel reservation. Stores check-in and check-out dates, wether breakfast or all-inclusive is included, and the total amount due.
/// Linked to a specific <see cref="Room"/> and the <see cref="User"/> who created the reservation, and maintance a collection of associated clients 
/// through <see cref="ReservationClient"/>.
/// </summary>
public partial class Reservation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Room is required.")]
    [Column("room_id")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "User is required.")]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Check-in date is required.")]
    [Column("check_in_date")]
    public DateOnly CheckInDate { get; set; }

    [Required(ErrorMessage = "Check-out date is required.")]
    [Column("check_out_date")]
    public DateOnly CheckOutDate { get; set; }

    [Column("breakfast_included")]
    public bool BreakfastIncluded { get; set; }

    [Column("all_inclusive")]
    public bool AllInclusive { get; set; }

    [Column("total_amount", TypeName = "decimal(10, 2)")]
    [Range(0, 99999999.99, ErrorMessage = "Total amount must be a positive value.")]
    public decimal? TotalAmount { get; set; }

    [InverseProperty("Reservation")]
    public virtual ICollection<ReservationClient> ReservationClients { get; set; } = new List<ReservationClient>();

    [ForeignKey("RoomId")]
    [InverseProperty("Reservations")]
    public virtual Room Room { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Reservations")]
    public virtual User User { get; set; } = null!;
}