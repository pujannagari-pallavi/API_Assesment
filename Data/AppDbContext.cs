using API_Assesment.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;


namespace API_Assesment.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        

        public DbSet<Event> Events { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<SessionParticipants> SessionParticipants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>()
                .HasMany(e => e.Sessions)
                .WithOne(s => s.Event)
                .HasForeignKey(s => s.EventId);
            modelBuilder.Entity<Session>()
                .HasMany(s => s.SessionParticipants)
                .WithOne(sp => sp.Session)
                .HasForeignKey(sp => sp.SessionId);

           
            modelBuilder.Entity<Participant>()
                .HasMany(p => p.SessionParticipants)
                .WithOne(sp => sp.Participant)
                .HasForeignKey(sp => sp.ParticipantId);
            modelBuilder.Entity<Participant>()
                .HasIndex(p => p.Email)
                .IsUnique();



            modelBuilder.Entity<SessionParticipants>()
                .HasKey(sp => new { sp.SessionId, sp.ParticipantId });
            modelBuilder.Entity<SessionParticipants>()
                .HasOne(sp => sp.Session)
                .WithMany(s => s.SessionParticipants)
                .HasForeignKey(sp => sp.SessionId);
            modelBuilder.Entity<SessionParticipants>()
                .HasOne(sp => sp.Participant)
                .WithMany(p => p.SessionParticipants)
                .HasForeignKey(sp => sp.ParticipantId);
            // Seed initial data
            modelBuilder.Entity<Event>().HasData(
                new Event { EventId = 1, Tittle = "Tech Conference 2024",Description="valuable tech conference to change your life", Date = new DateTime(2024, 9, 15), Location = "New York" },
                new Event { EventId = 2, Tittle = "Health Summit 2024",Description="Speech on health ", Date = new DateTime(2024, 10, 20), Location = "Los Angeles" }
            );
            modelBuilder.Entity<Session>().HasData(
                new Session { SessionId = 1, Tittle = "AI and the Future", Speaker = "Raghav", StartTime = new DateTime(2024, 9, 15, 10, 0, 0), EndTime = new DateTime(2024, 9, 15, 11, 0, 0), EventId = 1 },
                new Session { SessionId = 2, Tittle = "Cybersecurity Trends", Speaker = "Shivan", StartTime = new DateTime(2024, 9, 15, 11, 30, 0), EndTime = new DateTime(2024, 9, 15, 12, 30, 0), EventId = 1 },
                new Session { SessionId = 3, Tittle = "Mental Health Awareness", Speaker = "gagan", StartTime = new DateTime(2024, 10, 20, 10, 0, 0), EndTime = new DateTime(2024, 10, 20, 11, 0, 0), EventId = 2 }
            );
            modelBuilder.Entity<Participant>().HasData(
                new Participant { ParticipantId = 1, Name = "pallavi", Email = "pallavi@gmail.com", Phone = "1234567890" },
                new Participant { ParticipantId = 2, Name = "isha", Email = "isha@gmail.com", Phone = "0987654321" }
                );
            modelBuilder.Entity<SessionParticipants>().HasData(
                new SessionParticipants { SessionId = 1, ParticipantId = 1 },
                new SessionParticipants { SessionId = 2, ParticipantId = 1 },
                new SessionParticipants { SessionId = 3, ParticipantId = 2 }
                );
        }
    }
}
