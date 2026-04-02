using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models
///<summary>
/// Represents the Entity Framework Core database context for authentication and authorization. 
/// Extends <see cref="IdentityDbContext{TUser}"/> with <see cref="ApplicationUser"/> to provide built-in Identity tables 
/// such as users, roles, and claims.
/// </summary>
{
    public class AuthDbContext : IdentityDbContext<ApplicationUser>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options)
        {
        }
    }
}