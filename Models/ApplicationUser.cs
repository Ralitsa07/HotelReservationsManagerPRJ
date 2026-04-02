using Microsoft.AspNetCore.Identity;

namespace HotelReservationsManager.Models
///<summary>
/// Extends the default ASP.NET Core Identity user with additional personal information such as first and last name,
/// and the date the account was created. Serves as the primary user entity for authentication and authorization throughout the application.
/// </summary>
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}