using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents the many-to-many relationship between <see cref="Reservation"/> and <see cref="Client"/>. Each record uniquely links a client to 
/// a reservation, enforced by a composite unique index on <see cref="ReservationId"/> and <see cref="ClientId"/>.
/// </summary>

[Index("ReservationId", "ClientId", Name = "uq_reservation_client", IsUnique = true)]
public partial class ReservationClient
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Reservation is required.")]
    [Column("reservation_id")]
    public int ReservationId { get; set; }

    [Required(ErrorMessage = "Client is required.")]
    [Column("client_id")]
    public int ClientId { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("ReservationClients")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("ReservationId")]
    [InverseProperty("ReservationClients")]
    public virtual Reservation Reservation { get; set; } = null!;
}