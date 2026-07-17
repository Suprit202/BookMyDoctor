using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<CountryCodeLookup> CountryCodeLookups { get; set; }

    public virtual DbSet<CountryLookup> CountryLookups { get; set; }

    public virtual DbSet<DepartmentLookup> DepartmentLookups { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorLeave> DoctorLeaves { get; set; }

    public virtual DbSet<EntityLookup> EntityLookups { get; set; }

    public virtual DbSet<File> Files { get; set; }

    public virtual DbSet<FileLookup> FileLookups { get; set; }

    public virtual DbSet<Hospital> Hospitals { get; set; }

    public virtual DbSet<RoleLookUp> RoleLookUps { get; set; }

    public virtual DbSet<SpecializationLookup> SpecializationLookups { get; set; }

    public virtual DbSet<StateLookup> StateLookups { get; set; }

    public virtual DbSet<StatusLookup> StatusLookups { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserDesignation> UserDesignations { get; set; }

    public virtual DbSet<UserHospitalMapping> UserHospitalMappings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Appointm__3214EC076737B5F2");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF__Appointme__Creat__0E6E26BF");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())", "DF__Appointme__Updat__0F624AF8");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointment_DoctorTable");

            entity.HasOne(d => d.Hospital).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointment_Hospital");

            entity.HasOne(d => d.Status).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointment_Status");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditLog__3214EC07D70A7315");

            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Audit_User");
        });

        modelBuilder.Entity<CountryCodeLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CountryC__3214EC070AEF0069");

            entity.Property(e => e.Isocode).IsFixedLength();
        });

        modelBuilder.Entity<CountryLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CountryL__3214EC07A0B11726");
        });

        modelBuilder.Entity<DepartmentLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC075085E517");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Doctor__3214EC07A3017BBF");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithOne(p => p.Doctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doctor__UserId__3864608B");
        });

        modelBuilder.Entity<DoctorLeave>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorLe__3214EC0790EE373E");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorLeaves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DoctorLeave_DoctorTable");
        });

        modelBuilder.Entity<EntityLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EntityLo__3214EC077C3FE04E");
        });

        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Files__3214EC0792AD93A5");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.EntityTypeNavigation).WithMany(p => p.Files)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Files_Entity");

            entity.HasOne(d => d.FileTypeNavigation).WithMany(p => p.Files)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Files_FileType");

            entity.HasOne(d => d.User).WithMany(p => p.Files).HasConstraintName("FK_Files_User");
        });

        modelBuilder.Entity<FileLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FileLook__3214EC078723327F");
        });

        modelBuilder.Entity<Hospital>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Hospital__3214EC070D6EB150");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Country).WithMany(p => p.Hospitals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Hospital_Country");

            entity.HasOne(d => d.State).WithMany(p => p.Hospitals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Hospital_State");
        });

        modelBuilder.Entity<RoleLookUp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RoleLook__3214EC071C803105");
        });

        modelBuilder.Entity<SpecializationLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Speciali__3214EC071024386C");
        });

        modelBuilder.Entity<StateLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StateLoo__3214EC0768B24B31");
        });

        modelBuilder.Entity<StatusLookup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StatusLo__3214EC075F832FDC");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC071DA727B9");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CountryCodeNavigation).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CountryCodeLookUp_User");
        });

        modelBuilder.Entity<UserDesignation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserDesi__3214EC074F5007A3");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Department).WithMany(p => p.UserDesignations).HasConstraintName("FK_UserDesignation_Department");

            entity.HasOne(d => d.Role).WithMany(p => p.UserDesignations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserDesignation_Role");

            entity.HasOne(d => d.Specialization).WithMany(p => p.UserDesignations).HasConstraintName("FK_UserDesignation_Specialization");

            entity.HasOne(d => d.User).WithMany(p => p.UserDesignations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserDesignation_User");
        });

        modelBuilder.Entity<UserHospitalMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserHosp__3214EC07E2E2991F");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Hospital).WithMany(p => p.UserHospitalMappings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserHospital_Hospital");

            entity.HasOne(d => d.User).WithMany(p => p.UserHospitalMappings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserHospital_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
