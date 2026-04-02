using HotelReservationsManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register DateOnly model binder so date inputs work correctly
            builder.Services.AddRazorPages()
                .AddMvcOptions(options =>
                {
                    options.ModelBinderProviders.Insert(0, new DateOnlyModelBinderProvider());
                });

            builder.Services.AddDbContext<HotelReservationsManagerContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("HotelReservationsManagerContext")));

            builder.Services.AddDbContext<AuthDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("HotelReservationsManagerContext")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                options.User.RequireUniqueEmail = true;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(24);
                options.SlidingExpiration = true;
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                SeedRolesAsync(services).GetAwaiter().GetResult();
                SeedAdminUserAsync(services).GetAwaiter().GetResult();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Block released employees even if already logged in
            app.Use(async (context, next) =>
            {
                if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
                {
                    var path = context.Request.Path.Value ?? "";
                    bool isAccountPage = path.StartsWith("/Account/Logout", StringComparison.OrdinalIgnoreCase)
                                      || path.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase);

                    if (!isAccountPage)
                    {
                        var dbContext = context.RequestServices.GetRequiredService<HotelReservationsManagerContext>();
                        string? email = context.User.Identity.Name;
                        var employee = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

                        if (employee == null || !employee.IsActive || employee.ReleaseDate != null)
                        {
                            var signInManager = context.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
                            await signInManager.SignOutAsync();
                            context.Response.Redirect("/Account/Login");
                            return;
                        }
                    }
                }

                await next();
            });

            app.Use(async (context, next) =>
            {
                var dbContext = context.RequestServices.GetRequiredService<HotelReservationsManagerContext>();
                var today = DateOnly.FromDateTime(DateTime.Today);

                var overdueRoomIds = await dbContext.Reservations
                    .Where(r => r.CheckOutDate <= today)
                    .Select(r => r.RoomId)
                    .Distinct()
                    .ToListAsync();

                if (overdueRoomIds.Any())
                {
                    var roomsToFree = await dbContext.Rooms
                        .Where(r => overdueRoomIds.Contains(r.Id) && !r.IsFree)
                        .ToListAsync();

                    foreach (var room in roomsToFree)
                        room.IsFree = true;

                    if (roomsToFree.Any())
                        await dbContext.SaveChangesAsync();
                }

                await next();
            });

            app.MapRazorPages();

            app.Run();
        }

        private static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<HotelReservationsManagerContext>();

            string adminEmail = "admin@hotel.com";
            string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(user, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");
            }

            var hotelAdmin = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (hotelAdmin == null)
            {
                context.Users.Add(new User
                {
                    Username = adminEmail,
                    Password = adminPassword,
                    FirstName = "System",
                    MiddleName = null,
                    LastName = "Admin",
                    Egn = null,
                    MobileNumber = null,
                    Email = adminEmail,
                    HireDate = DateOnly.FromDateTime(DateTime.Today),
                    IsActive = true,
                    ReleaseDate = null,
                    IsAdmin = true
                });

                await context.SaveChangesAsync();
            }
        }
    }
}