using Microsoft.EntityFrameworkCore;

namespace HotelReservationsManager.Models;
/// <summary>
/// Represents the primary Entity Framework database context for the Hotel Reservations Manager application.
/// Exposes <see cref="DbSet{TEntity}"/> collections for <see cref="Client"/>, <see cref="Reservation"/>, <see cref="ReservationClient"/>,
/// <see cref="Room"/>, and <see cref="User"/>. Configures entity relationships, primary keys, and delete behaviors through the Fluent API
/// in <see cref="OnModelCreating(ModelBuilder)"/>.
/// </summary>
public partial class HotelReservationsManagerContext : DbContext
{
    public HotelReservationsManagerContext()
    {
    }

    public HotelReservationsManagerContext(DbContextOptions<HotelReservationsManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<ReservationClient> ReservationClients { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clients__3213E83FEA01E228");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reservat__3213E83F0150312A");

            entity.HasOne(d => d.Room).WithMany(p => p.Reservations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_res_room");

            entity.HasOne(d => d.User).WithMany(p => p.Reservations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_res_user");
        });

        modelBuilder.Entity<ReservationClient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reservat__3213E83F6844A288");

            entity.HasOne(d => d.Client).WithMany(p => p.ReservationClients).HasConstraintName("fk_rc_client");

            entity.HasOne(d => d.Reservation).WithMany(p => p.ReservationClients).HasConstraintName("fk_rc_res");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rooms__3213E83F6852EF27");

            entity.Property(e => e.IsFree).HasDefaultValue(true);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83F67987763");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}