using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Models.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Line> Lines => Set<Line>();
    public DbSet<Stop> Stops => Set<Stop>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripStatusHistory> TripStatusHistory => Set<TripStatusHistory>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<ServiceCalendar> ServiceCalendars => Set<ServiceCalendar>();
    public DbSet<ServiceCalendarException> ServiceCalendarExceptions=> Set<ServiceCalendarException>();
    public DbSet<ScheduledTrip> ScheduledTrips => Set<ScheduledTrip>();
    public DbSet<ScheduledStopTime> ScheduledStopTimes => Set<ScheduledStopTime>();
    public DbSet<BalanceAdjustment> BalanceAdjustments => Set<BalanceAdjustment>();
    public DbSet<TicketValidityAdjustment> TicketValidityAdjustments => Set<TicketValidityAdjustment>();
    public DbSet<TripPlannedStopTime> TripPlannedStopTimes => Set<TripPlannedStopTime>();
    public DbSet<TicketRefund> TicketRefunds => Set<TicketRefund>();
    public DbSet<TripActualStopTime> TripActualStopTimes => Set<TripActualStopTime>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .Property(u => u.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TicketType>()
            .Property(tt => tt.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BalanceAdjustment>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Amount)
                .HasPrecision(18, 2);

            entity.Property(x => x.BalanceBefore)
                .HasPrecision(18, 2);

            entity.Property(x => x.BalanceAfter)
                .HasPrecision(18, 2);

            entity.Property(x => x.Reason)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Admin)
                .WithMany()
                .HasForeignKey(x => x.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.CreatedAt
            });
        });
        
        modelBuilder.Entity<Stop>(entity =>
        {
            // Istniejący unikalny identyfikator zewnętrzny
            entity.HasIndex(s => s.ExternalId)
                .IsUnique();

            // Typ obiektu OpenStreetMap: node, way, relation
            entity.Property(s => s.OsmType)
                .HasMaxLength(10);

            // Unikalny identyfikator obiektu OpenStreetMap
            entity.HasIndex(s => new
            {
                s.OsmType,
                s.OsmId
            })
            .IsUnique()
            .HasFilter("\"OsmId\" IS NOT NULL AND \"OsmType\" IS NOT NULL");

            // Identyfikator przystanku w systemie MPK
            entity.HasIndex(s => s.ExternalMpkStopId)
                .IsUnique()
                .HasFilter("\"ExternalMpkStopId\" IS NOT NULL");

            // Oficjalny numer przystanku MPK, np. 00761
            entity.Property(s => s.ExternalMpkStopNumber)
                .HasMaxLength(20);

            entity.HasIndex(s => s.ExternalMpkStopNumber);
        });

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasOne(r => r.Line)
                .WithMany()
                .HasForeignKey(r => r.LineId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(150);

            // Unikalny identyfikator wariantu MPK
            entity.HasIndex(r => r.ExternalVariantId)
                .IsUnique()
                .HasFilter("\"ExternalVariantId\" IS NOT NULL");

            entity.Property(r => r.GeometryJson)
                .HasColumnType("jsonb");

            entity.Property(r => r.GeometryInputHash)
                .HasMaxLength(64);
        });
        
        modelBuilder.Entity<ServiceCalendar>(entity =>
        {
            entity.Property(sc => sc.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_ServiceCalendar_ValidDates",
                "\"ValidFrom\" <= \"ValidTo\""
            ));
        });

        modelBuilder.Entity<ServiceCalendarException>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.ServiceCalendar)
                .WithMany(sc => sc.Exceptions)
                .HasForeignKey(e => e.ServiceCalendarId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new
            {
                e.ServiceCalendarId,
                e.Date
            }).IsUnique();
        });

        modelBuilder.Entity<ScheduledStopTime>(entity =>
        {
            entity.HasOne(sst => sst.ScheduledTrip)
                .WithMany(st => st.StopTimes)
                .HasForeignKey(sst => sst.ScheduledTripId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sst => sst.RouteStop)
                .WithMany()
                .HasForeignKey(sst => sst.RouteStopId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(sst => new
            {
                sst.ScheduledTripId,
                sst.RouteStopId
            }).IsUnique();
        });

        modelBuilder.Entity<ScheduledTrip>(entity =>
        {
            entity.HasOne(st => st.Route)
                .WithMany()
                .HasForeignKey(st => st.RouteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(st => st.ServiceCalendar)
                .WithMany(sc => sc.ScheduledTrips)
                .HasForeignKey(st => st.ServiceCalendarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unikalny identyfikator kursu MPK
            entity.HasIndex(st => st.ExternalRunId)
                .IsUnique()
                .HasFilter("\"ExternalRunId\" IS NOT NULL");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasOne(t => t.ScheduledTrip)
                .WithMany(st => st.Trips)
                .HasForeignKey(t => t.ScheduledTripId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => new
            {
                t.ScheduledTripId,
                t.Date
            }).IsUnique();
        });

        modelBuilder.Entity<TripStatusHistory>(entity =>
        {
            entity.ToTable("TripStatusHistory");

            entity.HasKey(h => h.Id);

            entity.HasOne(h => h.Trip)
                .WithMany(t => t.StatusHistory)
                .HasForeignKey(h => h.TripId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(h => h.Reason)
                .HasMaxLength(500);

            entity.HasIndex(h => new
            {
                h.TripId,
                h.ChangedAt
            });
        });

        modelBuilder.Entity<TripPlannedStopTime>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.HasOne(t => t.Trip)
                .WithMany(t => t.PlannedStopTimes)
                .HasForeignKey(t => t.TripId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.RouteStop)
                .WithMany()
                .HasForeignKey(t => t.RouteStopId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => new
            {
                t.TripId,
                t.RouteStopId
            }).IsUnique();

            entity.HasIndex(t => new
            {
                t.TripId,
                t.Sequence
            }).IsUnique();
        });

        modelBuilder.Entity<TripActualStopTime>(entity =>
        {
            entity.HasKey(t => t.TripPlannedStopTimeId);

            entity.HasOne(t => t.PlannedStopTime)
                .WithOne(t => t.ActualStopTime)
                .HasForeignKey<TripActualStopTime>(
                    t => t.TripPlannedStopTimeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TripActualStopTime_Chronology",
                "\"ActualArrivalAt\" IS NULL OR " +
                "\"ActualDepartureAt\" IS NULL OR " +
                "\"ActualArrivalAt\" <= \"ActualDepartureAt\""
            ));

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TripActualStopTime_HasEvent",
                "\"ActualArrivalAt\" IS NOT NULL OR " +
                "\"ActualDepartureAt\" IS NOT NULL"
            ));
        });

        modelBuilder.Entity<TicketValidityAdjustment>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Reason)
                .HasMaxLength(500)
                .IsRequired();

            entity.HasOne(x => x.Ticket)
                .WithMany()
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Admin)
                .WithMany()
                .HasForeignKey(x => x.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.TicketId, x.CreatedAt });
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.HasOne(rs => rs.Line)
                .WithMany(l => l.RouteStops)
                .HasForeignKey(rs => rs.LineId);

            entity.HasOne(rs => rs.Stop)
                .WithMany(s => s.RouteStops)
                .HasForeignKey(rs => rs.StopId);

            // Nowa relacja z wariantem trasy
            entity.HasOne(rs => rs.Route)
                .WithMany(r => r.RouteStops)
                .HasForeignKey(rs => rs.RouteId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(rs => new
            {
                rs.RouteId,
                rs.Sequence
            })
            .IsUnique()
            .HasFilter("\"RouteId\" IS NOT NULL");

        });

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.SideNumber)
            .IsUnique();

        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.TransactionId)
            .IsUnique();

        modelBuilder.Entity<Payment>()
        .ToTable(t => t.HasCheckConstraint(
            "CK_Payment_PaymentMethod",
            "\"PaymentMethod\" IN (1, 2, 3)"
        ));

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasOne<ScheduledTrip>()
                .WithMany()
                .HasForeignKey(t => t.ScheduledTripId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => t.ScheduledTripId);

            entity.Property(t => t.ServiceDate)
                .HasColumnType("date");
        });

        modelBuilder.Entity<TicketRefund>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Amount)
                .HasPrecision(18, 2);

            entity.Property(r => r.BalanceBefore)
                .HasPrecision(18, 2);

            entity.Property(r => r.BalanceAfter)
                .HasPrecision(18, 2);

            entity.Property(r => r.RefundedAt)
                .IsRequired();

            entity.HasOne(r => r.Ticket)
                .WithMany()
                .HasForeignKey(r => r.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Trip)
                .WithMany()
                .HasForeignKey(r => r.TripId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => r.TicketId)
                .IsUnique();

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TicketRefund_Amount",
                "\"Amount\" >= 0"
            ));
        });

        SeedUserData(modelBuilder);
        SeedEconomicData(modelBuilder);
        SeedVehiclesData(modelBuilder);
        SeedPaymentsData(modelBuilder);
        SeedTicketsData(modelBuilder);
    }

    private void SeedUserData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Piotr",
                Surname = "Kierowca",
                Email = "driver@driver.com",
                PasswordHash = "$2a$12$3s7iX0hZX00hn6JFwKJ06elVcg0A5mw9LVx4QHvaZW.Q3MWEyrPA2", //admin123
                Role = UserRole.Driver,
                Balance = 100.00m
            },
            new User
            {
                Id = 2,
                Name = "Piotr",
                Surname = "Bołoz",
                Email = "user@user.com",
                PasswordHash = "$2a$12$3s7iX0hZX00hn6JFwKJ06elVcg0A5mw9LVx4QHvaZW.Q3MWEyrPA2", //user123
                Role = UserRole.Passenger,
                Balance = 150.00m
            },
            new User
            {
                Id = 3,
                Name = "Dominik",
                Surname = "Florek",
                Email = "admin@admin.com",
                PasswordHash = "$2a$12$3s7iX0hZX00hn6JFwKJ06elVcg0A5mw9LVx4QHvaZW.Q3MWEyrPA2", //user123
                Role = UserRole.Admin,
                Balance = 100.00m
            }
        );
    }

    private void SeedPaymentsData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().HasData(
            new Payment
            {
                Id = 1,
                UserId = 2,
                Amount = 20.00m,
                Currency = Currency.PLN,
                ExchangeRate = 1.00m,
                AmountInBaseCurrency = 20.00m,
                PaymentMethod = PaymentMethod.Card,
                TransactionId = "TNX-20260520-A1B2C3D4",
                Status = PaymentStatus.Completed,
                CreatedAt = new DateTime(2026, 5, 20, 10, 0, 0, DateTimeKind.Utc)
            },
            new Payment
            {
                Id = 2,
                UserId = 2,
                Amount = 30.00m,
                Currency = Currency.PLN,
                ExchangeRate = 1.00m,
                AmountInBaseCurrency = 30.00m,
                PaymentMethod = PaymentMethod.Card,
                TransactionId = "TNX-20260521-E5F6G7H8",
                Status = PaymentStatus.Completed,
                CreatedAt = new DateTime(2026, 5, 21, 14, 30, 0, DateTimeKind.Utc)
            }
        );
    }

    private void SeedEconomicData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TicketType>().HasData(
            new TicketType { Id = 1, Name = "Normalny - Miejski", Price = 4.00m, ZoneLimit = 0, DurationInMinutes = 0 },
            new TicketType { Id = 2, Name = "Ustawowy Ulgowy - Miejski", Price = 2.00m, ZoneLimit = 0, DurationInMinutes = 0 },
            new TicketType { Id = 3, Name = "Lokalny Ulgowy - Miejski", Price = 2.35m, ZoneLimit = 0, DurationInMinutes = 0 },

            new TicketType { Id = 4, Name = "Normalny - Strefa 1", Price = 4.80m, ZoneLimit = 1, DurationInMinutes = 0 },
            new TicketType { Id = 5, Name = "Ustawowy Ulgowy - Strefa 1", Price = 2.40m, ZoneLimit = 1, DurationInMinutes = 0 },
            new TicketType { Id = 6, Name = "Lokalny Ulgowy - Strefa 1", Price = 2.65m, ZoneLimit = 1, DurationInMinutes = 0 },

            new TicketType { Id = 7, Name = "Normalny - Strefa 2", Price = 5.90m, ZoneLimit = 2, DurationInMinutes = 0 },
            new TicketType { Id = 8, Name = "Ustawowy Ulgowy - Strefa 2", Price = 2.95m, ZoneLimit = 2, DurationInMinutes = 0 },
            new TicketType { Id = 9, Name = "Lokalny Ulgowy - Strefa 2", Price = 3.10m, ZoneLimit = 2, DurationInMinutes = 0 },

            new TicketType { Id = 10, Name = "Gminny Normalny", Price = 3.00m, ZoneLimit = 1, DurationInMinutes = 0 },
            new TicketType { Id = 11, Name = "Gminny Ustawowy Ulgowy", Price = 1.50m, ZoneLimit = 1, DurationInMinutes = 0 },
            new TicketType { Id = 12, Name = "Gminny Lokalny Ulgowy", Price = 1.80m, ZoneLimit = 1, DurationInMinutes = 0 },

            new TicketType { Id = 13, Name = "Przesiadkowy 60 min - Normalny", Price = 7.00m, ZoneLimit = 99, DurationInMinutes = 60 },
            new TicketType { Id = 14, Name = "Przesiadkowy 60 min - Ustawowy Ulgowy", Price = 3.50m, ZoneLimit = 99, DurationInMinutes = 60 },
            new TicketType { Id = 15, Name = "Przesiadkowy 60 min - Lokalny Ulgowy", Price = 3.90m, ZoneLimit = 99, DurationInMinutes = 60 },

            new TicketType { Id = 16, Name = "Przesiadkowy 4h - Normalny", Price = 12.60m, ZoneLimit = 99, DurationInMinutes = 240 },
            new TicketType { Id = 17, Name = "Przesiadkowy 4h - Ustawowy Ulgowy", Price = 6.30m, ZoneLimit = 99, DurationInMinutes = 240 },
            new TicketType { Id = 18, Name = "Przesiadkowy 4h - Lokalny Ulgowy", Price = 7.20m, ZoneLimit = 99, DurationInMinutes = 240 }
        );
    }

    private void SeedVehiclesData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle { Id = 1, SideNumber = "101", Model = "Solaris Urbino 12", IsActive = true },
            new Vehicle { Id = 2, SideNumber = "102", Model = "Solaris Urbino 12", IsActive = true },
            new Vehicle { Id = 3, SideNumber = "103", Model = "Solaris Urbino 12", IsActive = true },
            new Vehicle { Id = 4, SideNumber = "104", Model = "Solaris Urbino 12", IsActive = true },
            new Vehicle { Id = 5, SideNumber = "105", Model = "Solaris Urbino 12", IsActive = true },

            new Vehicle { Id = 6, SideNumber = "201", Model = "Solaris Urbino 18", IsActive = true },
            new Vehicle { Id = 7, SideNumber = "202", Model = "Solaris Urbino 18", IsActive = true },

            new Vehicle { Id = 8, SideNumber = "301", Model = "Mercedes-Benz Citaro", IsActive = true },
            new Vehicle { Id = 9, SideNumber = "302", Model = "Mercedes-Benz Citaro", IsActive = true },
            new Vehicle { Id = 10, SideNumber = "303", Model = "Mercedes-Benz Citaro", IsActive = true },

            new Vehicle { Id = 11, SideNumber = "401", Model = "Autosan SanCity 9LE", IsActive = true },
            new Vehicle { Id = 12, SideNumber = "402", Model = "Autosan SanCity 9LE", IsActive = true },
            new Vehicle { Id = 13, SideNumber = "403", Model = "Autosan SanCity 12LF", IsActive = true },

            new Vehicle { Id = 14, SideNumber = "501", Model = "MAN Lion's City", IsActive = true },
            new Vehicle { Id = 15, SideNumber = "502", Model = "MAN Lion's City", IsActive = true },

            new Vehicle { Id = 16, SideNumber = "601", Model = "Iveco Daily 70C", IsActive = true },
            new Vehicle { Id = 17, SideNumber = "602", Model = "Iveco Daily 70C", IsActive = true }
        );
    }
    private void SeedTicketsData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>().HasData(
            // New Ticket
            new Ticket
            {
                Id = 1,
                UserId = 2,
                TicketTypeId = 1, // Normalny - Miejski (4.00 PLN)
                Price = 4.00m,
                PurchasedAt = new DateTime(2026, 5, 30, 15, 0, 0, DateTimeKind.Utc),
                IsValidated = false,
                VehicleId = null,
                ValidFrom = null,
                ValidTo = null
            },

            // Active
            new Ticket
            {
                Id = 2,
                UserId = 2,
                TicketTypeId = 13, // Przesiadkowy 60 min - Normalny (7.00 PLN)
                Price = 7.00m,
                PurchasedAt = new DateTime(2026, 5, 31, 18, 0, 0, DateTimeKind.Utc),
                IsValidated = true,
                VehicleId = 1, // Solaris Urbino 12 (101)
                ValidFrom = new DateTime(2026, 5, 31, 18, 5, 0, DateTimeKind.Utc),
                ValidTo = new DateTime(2026, 5, 31, 19, 5, 0, DateTimeKind.Utc)
            },

            // Expired
            new Ticket
            {
                Id = 3,
                UserId = 2,
                TicketTypeId = 13, // Przesiadkowy 60 min - Normalny (7.00 PLN)
                Price = 7.00m,
                PurchasedAt = new DateTime(2026, 5, 25, 8, 0, 0, DateTimeKind.Utc),
                IsValidated = true,
                VehicleId = 8, // Mercedes-Benz Citaro (301)
                ValidFrom = new DateTime(2026, 5, 25, 8, 10, 0, DateTimeKind.Utc),
                ValidTo = new DateTime(2026, 5, 25, 9, 10, 0, DateTimeKind.Utc)
            }
        );
    }
}
