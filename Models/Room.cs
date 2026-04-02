using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents a hotel room, Stores details such as capacity, type, room number, and a separate pre-night prices for adults and children.
/// Tracks aviability through flag indicating wether the room is currently free, and maintains a collection of associated <see cref="Reservation"/> records.
/// </summary>

[Index("Number", Name = "UQ__Rooms__FD291E416BD6D9CF", IsUnique = true)]
public partial class Room
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Capacity is required.")]
    [Column("capacity")]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1.")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Room type is required.")]
    [Column("type")]
    [StringLength(50, ErrorMessage = "Room type cannot exceed 50 characters.")]
    public string Type { get; set; } = null!;

    [Column("is_free")]
    public bool IsFree { get; set; }

    [Required(ErrorMessage = "Adult price is required.")]
    [Column("price_adult", TypeName = "decimal(10, 2)")]
    [Range(0.01, 99999999.99, ErrorMessage = "Adult price must be greater than 0.")]
    public decimal PriceAdult { get; set; }

    [Required(ErrorMessage = "Kid price is required.")]
    [Column("price_kid", TypeName = "decimal(10, 2)")]
    [Range(0.01, 99999999.99, ErrorMessage = "Kid price must be greater than 0.")]
    public decimal PriceKid { get; set; }

    [Required(ErrorMessage = "Room number is required.")]
    [Column("number")]
    [Range(1, int.MaxValue, ErrorMessage = "Room number must be greater than 0.")]
    public int Number { get; set; }

    [InverseProperty("Room")]
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}