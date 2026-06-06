using System;
using System.Collections.Generic;
using APBD05_Hospital_ERD.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD05_Hospital_ERD.Data;
 
public class DatabaseContext : DbContext
{
    public DbSet<Ward> Wards { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<BedAssignment> BedAssignments { get; set; }
 
    protected DatabaseContext() { }
 
    public DatabaseContext(DbContextOptions options) : base(options) { }
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Ward ----------
        modelBuilder.Entity<Ward>(e =>
        {
            e.ToTable("Wards");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityColumn();
            e.Property(x => x.Name).HasColumnType("nvarchar(300)").IsRequired();
            e.Property(x => x.Description).HasColumnType("nvarchar(max)").IsRequired();
        });
 
        // ---------- BedType ----------
        modelBuilder.Entity<BedType>(e =>
        {
            e.ToTable("BedTypes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityColumn();
            e.Property(x => x.Name).HasColumnType("nvarchar(300)").IsRequired();
            e.Property(x => x.Description).HasColumnType("nvarchar(max)").IsRequired();
        });
 
        // ---------- Room ----------
        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("Rooms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnType("varchar(4)").IsRequired();
            e.Property(x => x.HasTv).IsRequired();
 
            e.HasOne(x => x.Ward)
             .WithMany(w => w.Rooms)
             .HasForeignKey(x => x.WardId)
             .HasConstraintName("Room_Ward");
        });
 
        // ---------- Bed ----------
        modelBuilder.Entity<Bed>(e =>
        {
            e.ToTable("Beds");
            e.HasKey(x => x.Id);
            // No IDENTITY — Id is manually set in the SQL
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.RoomId).HasColumnType("varchar(4)").IsRequired();
 
            e.HasOne(x => x.Room)
             .WithMany(r => r.Beds)
             .HasForeignKey(x => x.RoomId)
             .HasConstraintName("Beds_Rooms");
 
            e.HasOne(x => x.BedType)
             .WithMany(bt => bt.Beds)
             .HasForeignKey(x => x.BedTypeId)
             .HasConstraintName("Beds_BedTypes");
        });
 
        // ---------- Patient ----------
        modelBuilder.Entity<Patient>(e =>
        {
            e.ToTable("Patients");
            e.HasKey(x => x.Pesel);
            e.Property(x => x.Pesel).HasColumnType("char(11)").IsRequired();
            e.Property(x => x.FirstName).HasColumnType("nvarchar(50)").IsRequired();
            e.Property(x => x.LastName).HasColumnType("nvarchar(100)").IsRequired();
            e.Property(x => x.Age).IsRequired();
            e.Property(x => x.Sex).IsRequired();
        });
 
        // ---------- Admission ----------
        modelBuilder.Entity<Admission>(e =>
        {
            e.ToTable("Admissions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityColumn();
            e.Property(x => x.AdmissionDate).HasColumnType("datetime").IsRequired();
            e.Property(x => x.DischargeDate).HasColumnType("datetime");
            e.Property(x => x.PatientPesel).HasColumnType("char(11)").IsRequired();
 
            e.HasOne(x => x.Patient)
             .WithMany(p => p.Admissions)
             .HasForeignKey(x => x.PatientPesel)
             .HasConstraintName("Admissions_Patients");
 
            e.HasOne(x => x.Ward)
             .WithMany(w => w.Admissions)
             .HasForeignKey(x => x.WardId)
             .HasConstraintName("Admissions_Wards");
        });
 
        // ---------- BedAssignment ----------
        modelBuilder.Entity<BedAssignment>(e =>
        {
            e.ToTable("BedAssignments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityColumn();
            e.Property(x => x.PatientPesel).HasColumnType("char(11)").IsRequired();
            // "From" and "To" are reserved keywords in SQL Server → map explicitly
            e.Property(x => x.From).HasColumnName("From").HasColumnType("datetime").IsRequired();
            e.Property(x => x.To).HasColumnName("To").HasColumnType("datetime");
 
            e.HasOne(x => x.Patient)
             .WithMany(p => p.BedAssignments)
             .HasForeignKey(x => x.PatientPesel)
             .HasConstraintName("BedAssignments_Patients");
 
            e.HasOne(x => x.Bed)
             .WithMany(b => b.BedAssignments)
             .HasForeignKey(x => x.BedId)
             .HasConstraintName("BedAssignments_Beds");
        });
 
        // ============================================================
        // Seed data — mirrors the DML in create.sql
        // ============================================================
 
        modelBuilder.Entity<Ward>().HasData(
            new Ward { Id = 1, Name = "Kardiologia",  Description = "Oddział chorób serca i układu krążenia" },
            new Ward { Id = 2, Name = "Chirurgia",    Description = "Oddział chirurgii ogólnej" },
            new Ward { Id = 3, Name = "Ortopedia",    Description = "Oddział leczenia urazów i schorzeń kości" },
            new Ward { Id = 4, Name = "Pediatria",    Description = "Oddział dziecięcy" },
            new Ward { Id = 5, Name = "Neurologia",   Description = "Oddział chorób układu nerwowego" }
        );
 
        modelBuilder.Entity<BedType>().HasData(
            new BedType { Id = 1, Name = "Standard",            Description = "Łóżko standardowe" },
            new BedType { Id = 2, Name = "Intensywna terapia",  Description = "Łóżko OIOM" },
            new BedType { Id = 3, Name = "Rehabilitacyjne",     Description = "Łóżko rehabilitacyjne" },
            new BedType { Id = 4, Name = "Dziecięce",           Description = "Łóżko pediatryczne" },
            new BedType { Id = 5, Name = "Elektryczne",         Description = "Łóżko sterowane elektrycznie" }
        );
 
        modelBuilder.Entity<Patient>().HasData(
            new Patient { Pesel = "90010112345", FirstName = "Jan",     LastName = "Kowalski",     Age = 35, Sex = true  },
            new Patient { Pesel = "85050567890", FirstName = "Anna",    LastName = "Nowak",        Age = 40, Sex = false },
            new Patient { Pesel = "72031245678", FirstName = "Piotr",   LastName = "Wiśniewski",   Age = 53, Sex = true  },
            new Patient { Pesel = "04122098765", FirstName = "Zuzanna", LastName = "Kaczmarek",    Age = 20, Sex = false },
            new Patient { Pesel = "68111122233", FirstName = "Marek",   LastName = "Lewandowski",  Age = 57, Sex = true  }
        );
 
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = "A101", WardId = 1, HasTv = true  },
            new Room { Id = "B201", WardId = 2, HasTv = true  },
            new Room { Id = "C301", WardId = 3, HasTv = false },
            new Room { Id = "D401", WardId = 4, HasTv = true  },
            new Room { Id = "E501", WardId = 5, HasTv = false }
        );
 
        modelBuilder.Entity<Bed>().HasData(
            new Bed { Id = 1, RoomId = "A101", BedTypeId = 1 },
            new Bed { Id = 2, RoomId = "B201", BedTypeId = 2 },
            new Bed { Id = 3, RoomId = "C301", BedTypeId = 3 },
            new Bed { Id = 4, RoomId = "D401", BedTypeId = 4 },
            new Bed { Id = 5, RoomId = "E501", BedTypeId = 5 }
        );
 
        modelBuilder.Entity<Admission>().HasData(
            new Admission { Id = 1, AdmissionDate = DateTime.Parse("2026-05-01 10:00:00"), DischargeDate = DateTime.Parse("2026-05-05 14:00:00"), PatientPesel = "90010112345", WardId = 1 },
            new Admission { Id = 2, AdmissionDate = DateTime.Parse("2026-05-03 09:30:00"), DischargeDate = null,                                   PatientPesel = "85050567890", WardId = 2 },
            new Admission { Id = 3, AdmissionDate = DateTime.Parse("2026-05-06 12:15:00"), DischargeDate = DateTime.Parse("2026-05-10 11:00:00"), PatientPesel = "72031245678", WardId = 3 },
            new Admission { Id = 4, AdmissionDate = DateTime.Parse("2026-05-08 08:45:00"), DischargeDate = null,                                   PatientPesel = "04122098765", WardId = 4 },
            new Admission { Id = 5, AdmissionDate = DateTime.Parse("2026-05-09 16:20:00"), DischargeDate = null,                                   PatientPesel = "68111122233", WardId = 5 }
        );
 
        modelBuilder.Entity<BedAssignment>().HasData(
            new BedAssignment { Id = 1, PatientPesel = "90010112345", BedId = 1, From = DateTime.Parse("2026-05-01 10:30:00"), To = DateTime.Parse("2026-05-05 13:00:00") },
            new BedAssignment { Id = 2, PatientPesel = "85050567890", BedId = 2, From = DateTime.Parse("2026-05-03 10:00:00"), To = null },
            new BedAssignment { Id = 3, PatientPesel = "72031245678", BedId = 3, From = DateTime.Parse("2026-05-06 12:30:00"), To = DateTime.Parse("2026-05-10 10:30:00") },
            new BedAssignment { Id = 4, PatientPesel = "04122098765", BedId = 4, From = DateTime.Parse("2026-05-08 09:00:00"), To = null },
            new BedAssignment { Id = 5, PatientPesel = "68111122233", BedId = 5, From = DateTime.Parse("2026-05-09 17:00:00"), To = null }
        );
    }
}