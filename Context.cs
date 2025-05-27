using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;

namespace pbl3;
public class ToLam : DbContext {
#pragma warning disable CS8618
    public DbSet<Models.ReportInfo> ReportInfos {get; set;}
    public DbSet<Models.Report> Reports {get; set;}
    public DbSet<Models.Violation> Violations {get; set;}
    public DbSet<Models.Police> Polices {get; set;}
    public DbSet<Models.Person> People {get; set;}
    public DbSet<Models.Vehicle> Vehicles {get; set;}
    public DbSet<Models.Type> Types {get; set;}
    public DbSet<Models.Brand> Brands {get; set;}
#pragma warning restore CS8618

    protected override void OnConfiguring(DbContextOptionsBuilder opt)
    {
        opt.UseMySQL(new Connect().ToString());
    }

    protected override void OnModelCreating(ModelBuilder mod)
    {
        // Models.Brand
        mod.Entity<Models.Brand>()
            .HasKey(e => e.Id);
        mod.Entity<Models.Brand>()
            .Property(e => e.Ten)
            .IsRequired();

        // Models.Type
        mod.Entity<Models.Type>()
            .HasKey(e => e.Id);
        mod.Entity<Models.Type>()
            .Property(e => e.Ten)
            .IsRequired();

        // Models.Vehicles
        mod.Entity<Models.Vehicle>()
            .HasKey(e => e.Id);

        mod.Entity<Models.Vehicle>()
            .HasOne(e => e.Brand)
            .WithMany(e => e.Vehicles)
            .HasForeignKey(e => e.BrandId);

        mod.Entity<Models.Vehicle>()
            .HasOne(e => e.Type)
            .WithMany(e => e.Vehicles)
            .HasForeignKey(e => e.TypeId);

        mod.Entity<Models.Vehicle>()
            .HasOne(e => e.Owner)
            .WithMany(e => e.Vehicles)
            .HasForeignKey(e => e.OwnerId);

        // Models.Person
        mod.Entity<Models.Person>()
            .HasKey(e => e.CCCD);

        mod.Entity<Models.Person>()
            .Property(e => e.HoTen)
            .IsRequired();
        mod.Entity<Models.Person>()
            .Property(e => e.DiaChi)
            .IsRequired();
        mod.Entity<Models.Person>()
            .Property(e => e.SDT)
            .IsRequired();

        // Models.Police
        mod.Entity<Models.Police>()
            .HasKey(e => e.Id);
        mod.Entity<Models.Police>()
            .HasOne(e => e.Person)
            .WithOne()
            .HasForeignKey<Models.Police>(e => e.Id);

        mod.Entity<Models.Police>()
            .Property(e => e.CapBac)
            .IsRequired();
        mod.Entity<Models.Police>()
            .Property(e => e.SoThe)
            .IsRequired();
        mod.Entity<Models.Police>()
            .Property(e => e.DonVi)
            .IsRequired();
        mod.Entity<Models.Police>()
            .Property(e => e.Pass)
            .IsRequired();

        // Models.Violation
        mod.Entity<Models.Violation>()
            .HasKey(e => e.Id);

        mod.Entity<Models.Violation>()
            .Property(e => e.Id)
            .IsRequired();
        mod.Entity<Models.Violation>()
            .Property(e => e.MucPhat)
            .IsRequired();
        mod.Entity<Models.Violation>()
            .Property(e => e.DiemTru)
            .IsRequired();

        // Models.Report
        mod.Entity<Models.Report>()
            .HasKey(e => e.Id);

        mod.Entity<Models.Report>()
            .HasOne(e => e.Person)
            .WithMany(e => e.Reports)
            .HasForeignKey(e => e.PersonId);

        mod.Entity<Models.Report>()
            .HasOne(e => e.Police)
            .WithMany(e => e.Reports)
            .HasForeignKey(e => e.PoliceId);

        mod.Entity<Models.Report>()
            .HasOne(e => e.Vehicle)
            .WithMany(e => e.Reports)
            .HasForeignKey(e => e.VehicleId);

        mod.Entity<Models.Report>()
            .Property(e => e.NgayLap)
            .IsRequired();
        mod.Entity<Models.Report>()
            .Property(e => e.DiaDiem)
            .IsRequired();
        mod.Entity<Models.Report>()
            .Property(e => e.TongPhat)
            .IsRequired();
        mod.Entity<Models.Report>()
            .Property(e => e.TrangThai)
            .HasConversion<int>()
            .IsRequired();

        // Models.ReportInfo
        mod.Entity<Models.ReportInfo>()
            .HasKey(e => new {e.ReportId, e.ViolationId});

        mod.Entity<Models.ReportInfo>()
            .HasOne(e => e.Report)
            .WithMany(e => e.ReportInfos)
            .HasForeignKey(e => e.ReportId)
            .OnDelete(DeleteBehavior.Cascade);

        mod.Entity<Models.ReportInfo>()
            .HasOne(e => e.Violation)
            .WithMany(e => e.ReportInfos)
            .HasForeignKey(e => e.ViolationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

