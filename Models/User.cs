using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents a system user (employee). Stores personal and employment details
/// such as full name, EGN, mobile number, email, hire date, and an optional
/// release date for employees who are no longer active. Enforces uniqueness on
/// both username and EGN. Distinguishes between regular employees and administrators
/// via the <see cref="IsAdmin"/> flag, and tracks account status through
/// <see cref="IsActive"/>. Maintains a collection of <see cref="Reservation"/>
/// records created by the user.    `
/// </summary>

[Index("Egn", Name = "UQ__Users__C190274671F12A99", IsUnique = true)]
[Index("Username", Name = "UQ__Users__F3DBC572548BDEB4", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Username is required.")]
    [Column("username")]
    [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    [Column("password")]
    [StringLength(50, ErrorMessage = "Password cannot exceed 50 characters.")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "First name is required.")]
    [Column("first_name")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
    public string FirstName { get; set; } = null!;


    [Column("middle_name")]
    [StringLength(50, ErrorMessage = "Middle name cannot exceed 50 characters.")]
    public string? MiddleName { get; set; }

    [Required(ErrorMessage = "Last name is required.")]
    [Column("last_name")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
    public string LastName { get; set; } = null!;

    [Column("EGN")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "EGN must be exactly 10 characters.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "EGN must contain exactly 10 digits.")]
    public string? Egn { get; set; }

    [Column("mobile_number")]
    [StringLength(10, ErrorMessage = "Mobile number cannot exceed 10 characters.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Mobile number must contain digits only.")]
    public string? MobileNumber { get; set; }

    [Column("email")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Hire date is required.")]
    [Column("hire_date")]
    public DateOnly HireDate { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("release_date")]
    public DateOnly? ReleaseDate { get; set; }

    [Column("is_admin")]
    public bool IsAdmin { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
