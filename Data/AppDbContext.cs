using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;

namespace MovieAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MovieCategory> MovieCategories => Set<MovieCategory>();
    public DbSet<CinemaHall> CinemaHalls => Set<CinemaHall>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<MovieSession> MovieSessions => Set<MovieSession>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationDetail> ReservationDetails => Set<ReservationDetail>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Id).HasColumnName("id");
            entity.Property(user => user.Role).HasColumnName("role").HasMaxLength(50);
            entity.Property(user => user.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(user => user.FullName).HasColumnName("fullname").HasMaxLength(150);
            entity.Property(user => user.Password).HasColumnName("password").HasMaxLength(255);
            entity.Property(user => user.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasIndex(user => user.Email).IsUnique();
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.ToTable("Movies");
            entity.HasKey(movie => movie.Id);
            entity.Property(movie => movie.Id).HasColumnName("id");
            entity.Property(movie => movie.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(movie => movie.Description).HasColumnName("description").HasColumnType("text");
            entity.Property(movie => movie.ImagePath).HasColumnName("image_path").HasMaxLength(500);
            entity.Property(movie => movie.Rate).HasColumnName("rate").HasPrecision(5, 2);
            entity.Property(movie => movie.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.Property(movie => movie.IsDeleted).HasColumnName("IsDeleted").IsRequired();
            entity.HasQueryFilter(movie => !movie.IsDeleted);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Id).HasColumnName("id");
            entity.Property(category => category.Name).HasColumnName("name").HasMaxLength(100);
            entity.Property(category => category.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
        });

        modelBuilder.Entity<MovieCategory>(entity =>
        {
            entity.ToTable("movie_category");
            entity.HasKey(movieCategory => movieCategory.Id);
            entity.Property(movieCategory => movieCategory.Id).HasColumnName("id");
            entity.Property(movieCategory => movieCategory.MovieId).HasColumnName("movie_id");
            entity.Property(movieCategory => movieCategory.CategoryId).HasColumnName("category_id");
            entity.HasIndex(movieCategory => new { movieCategory.MovieId, movieCategory.CategoryId }).IsUnique();
            entity.HasOne(movieCategory => movieCategory.Movie)
                .WithMany(movie => movie.MovieCategories)
                .HasForeignKey(movieCategory => movieCategory.MovieId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(movieCategory => movieCategory.Category)
                .WithMany(category => category.MovieCategories)
                .HasForeignKey(movieCategory => movieCategory.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CinemaHall>(entity =>
        {
            entity.ToTable("CinemaHalls");
            entity.HasKey(hall => hall.Id);
            entity.Property(hall => hall.Id).HasColumnName("id");
            entity.Property(hall => hall.Name).HasColumnName("name").HasMaxLength(150);
            entity.Property(hall => hall.Capacity).HasColumnName("capacity");
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.ToTable("Seats");
            entity.HasKey(seat => seat.Id);
            entity.Property(seat => seat.Id).HasColumnName("id");
            entity.Property(seat => seat.HallId).HasColumnName("hall_id");
            entity.Property(seat => seat.RowNo).HasColumnName("rowNo");
            entity.Property(seat => seat.SeatNo).HasColumnName("SeatNo");
            entity.HasIndex(seat => new { seat.HallId, seat.RowNo, seat.SeatNo }).IsUnique();
            entity.HasOne(seat => seat.Hall)
                .WithMany(hall => hall.Seats)
                .HasForeignKey(seat => seat.HallId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovieSession>(entity =>
        {
            entity.ToTable("MovieSessions");
            entity.HasKey(session => session.Id);
            entity.Property(session => session.Id).HasColumnName("Id");
            entity.Property(session => session.MovieId).HasColumnName("MovieId");
            entity.Property(session => session.StartTime).HasColumnName("StartTime").HasColumnType("datetime");
            entity.Property(session => session.EndTime).HasColumnName("EndTime").HasColumnType("datetime");
            entity.Property(session => session.HallId).HasColumnName("HallId");
            entity.Property(session => session.Price).HasColumnName("Price").HasPrecision(10, 2);
            entity.Property(session => session.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasOne(session => session.Movie)
                .WithMany(movie => movie.Sessions)
                .HasForeignKey(session => session.MovieId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(session => session.Hall)
                .WithMany(hall => hall.Sessions)
                .HasForeignKey(session => session.HallId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.HasKey(reservation => reservation.Id);
            entity.Property(reservation => reservation.Id).HasColumnName("id");
            entity.Property(reservation => reservation.UserId).HasColumnName("user_id");
            entity.Property(reservation => reservation.MovieSessionId).HasColumnName("movie_session_id");
            entity.Property(reservation => reservation.ReservationDate).HasColumnName("reservation_date").HasColumnType("datetime");
            entity.Property(reservation => reservation.Status).HasColumnName("status").HasMaxLength(30);
            entity.HasOne(reservation => reservation.User)
                .WithMany(user => user.Reservations)
                .HasForeignKey(reservation => reservation.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(reservation => reservation.MovieSession)
                .WithMany(session => session.Reservations)
                .HasForeignKey(reservation => reservation.MovieSessionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReservationDetail>(entity =>
        {
            entity.ToTable("reserv_details");
            entity.HasKey(detail => detail.Id);
            entity.Property(detail => detail.Id).HasColumnName("id");
            entity.Property(detail => detail.ReservationId).HasColumnName("reservation_id");
            entity.Property(detail => detail.SeatId).HasColumnName("seat_id");
            entity.HasIndex(detail => new { detail.ReservationId, detail.SeatId }).IsUnique();
            entity.HasOne(detail => detail.Reservation)
                .WithMany(reservation => reservation.Details)
                .HasForeignKey(detail => detail.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(detail => detail.Seat)
                .WithMany(seat => seat.ReservationDetails)
                .HasForeignKey(detail => detail.SeatId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.HasKey(payment => payment.Id);
            entity.Property(payment => payment.Id).HasColumnName("id");
            entity.Property(payment => payment.ReservationId).HasColumnName("reservation_id");
            entity.Property(payment => payment.Amount).HasColumnName("amount").HasPrecision(10, 2);
            entity.Property(payment => payment.PaymentMethod).HasColumnName("payment_method").HasMaxLength(50);
            entity.Property(payment => payment.Status).HasColumnName("status").HasMaxLength(30);
            entity.Property(payment => payment.TransactionId).HasColumnName("transaction_id").HasMaxLength(100);
            entity.Property(payment => payment.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasOne(payment => payment.Reservation)
                .WithMany(reservation => reservation.Payments)
                .HasForeignKey(payment => payment.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
