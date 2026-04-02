using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents a hotel client. Stores personal details such as first and last name, mobile number, and email address, 
/// along with a flag indicating wether the client is an adult. Maintance a collection of reservations thorugh <see cref="ReservationClient"/>.
/// </summary>
public partial class Client
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [Column("first_name")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Last name is required.")]
    [Column("last_name")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
    public string LastName { get; set; } = null!;

    [Column("mobile_number")]
    [StringLength(10, ErrorMessage = "Mobile number cannot exceed 10 characters.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Mobile number must contain digits only.")]
    public string? MobileNumber { get; set; }

    [Column("email")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string? Email { get; set; }

    [Column("is_adult")]
    public bool IsAdult { get; set; }

    [InverseProperty("Client")]
    public virtual ICollection<ReservationClient> ReservationClients { get; set; } = new List<ReservationClient>();
}