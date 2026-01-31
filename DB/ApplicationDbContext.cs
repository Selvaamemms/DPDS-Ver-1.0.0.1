using System;
using System.Collections.Generic;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace EfCoreWinFormsApp.DB;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aspnetrole> Aspnetroles { get; set; }

    public virtual DbSet<Aspnetroleclaim> Aspnetroleclaims { get; set; }

    public virtual DbSet<Aspnetuser> Aspnetusers { get; set; }

    public virtual DbSet<Aspnetuserclaim> Aspnetuserclaims { get; set; }

    public virtual DbSet<Aspnetuserlogin> Aspnetuserlogins { get; set; }

    public virtual DbSet<Aspnetusertoken> Aspnetusertokens { get; set; }

    public virtual DbSet<Configuration> Configurations { get; set; }

    public virtual DbSet<Line> Lines { get; set; }

    public virtual DbSet<Models.Machine> Machines { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<Offset> Offsets { get; set; }

    public virtual DbSet<Models.Type> Types { get; set; }

    public virtual DbSet<Protocol> Protocols { get; set; }

    public virtual DbSet<Upload> Uploads { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            var connStr = Resources.DbConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                connStr = "server=127.0.0.1;port=3306;database=connectivity;user=root;password=groot";
            }
            optionsBuilder.UseMySql(connStr, Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"), x => x.EnableRetryOnFailure());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Aspnetrole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetroles");

            entity.HasIndex(e => e.NormalizedName, "NormalizedName").IsUnique();

            entity.Property(e => e.Id).HasMaxLength(256);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<Aspnetroleclaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetroleclaims");

            entity.HasIndex(e => e.RoleId, "RoleId");

            entity.Property(e => e.ClaimType).HasMaxLength(256);
            entity.Property(e => e.ClaimValue).HasMaxLength(256);
            entity.Property(e => e.RoleId).HasMaxLength(256);

            entity.HasOne(d => d.Role).WithMany(p => p.Aspnetroleclaims)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("aspnetroleclaims_ibfk_1");
        });

        modelBuilder.Entity<Aspnetuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetusers");

            entity.HasIndex(e => e.NormalizedEmail, "NormalizedEmail").IsUnique();

            entity.HasIndex(e => e.NormalizedUserName, "NormalizedUserName").IsUnique();

            entity.Property(e => e.Id).HasMaxLength(256);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(256);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.LockoutEnd).HasColumnType("datetime");
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.PasswordHash).HasColumnType("text");
            entity.Property(e => e.PhoneNumber).HasMaxLength(256);
            entity.Property(e => e.SecurityStamp).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.Property(e => e.Photo).HasColumnType("longblob");

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "Aspnetuserrole",
                    r => r.HasOne<Aspnetrole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("aspnetuserroles_ibfk_2"),
                    l => l.HasOne<Aspnetuser>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("aspnetuserroles_ibfk_1"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("aspnetuserroles");
                        j.HasIndex(new[] { "RoleId" }, "RoleId");
                        j.IndexerProperty<string>("UserId").HasMaxLength(256);
                        j.IndexerProperty<string>("RoleId").HasMaxLength(256);
                    });
        });

        modelBuilder.Entity<Aspnetuserclaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetuserclaims");

            entity.HasIndex(e => e.UserId, "UserId");

            entity.Property(e => e.ClaimType).HasMaxLength(256);
            entity.Property(e => e.ClaimValue).HasMaxLength(256);
            entity.Property(e => e.UserId).HasMaxLength(256);

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetuserclaims)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("aspnetuserclaims_ibfk_1");
        });

        modelBuilder.Entity<Aspnetuserlogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("aspnetuserlogins");

            entity.HasIndex(e => e.UserId, "UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(256);
            entity.Property(e => e.ProviderKey).HasMaxLength(256);
            entity.Property(e => e.ProviderDisplayName).HasMaxLength(256);
            entity.Property(e => e.UserId).HasMaxLength(256);

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetuserlogins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("aspnetuserlogins_ibfk_1");
        });

        modelBuilder.Entity<Aspnetusertoken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("aspnetusertokens");

            entity.Property(e => e.UserId).HasMaxLength(256);
            entity.Property(e => e.LoginProvider).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.Value).HasColumnType("text");

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetusertokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("aspnetusertokens_ibfk_1");
        });

        modelBuilder.Entity<Configuration>(entity =>
        {
            entity.HasKey(e => e.ConfigId).HasName("PRIMARY");

            entity.ToTable("configuration");

            entity.HasIndex(e => e.MachineId, "MachineID");

            entity.HasIndex(e => e.OffsetId, "OffsetId");

            entity.Property(e => e.BackUpLocation).HasMaxLength(250);
            entity.Property(e => e.Com)
                .HasMaxLength(10)
                .HasColumnName("COM");
            entity.Property(e => e.ConfigName).HasMaxLength(100);
            entity.Property(e => e.DownloadLocation).HasMaxLength(250);
            entity.Property(e => e.MachineId).HasColumnName("MachineID");
            entity.Property(e => e.Parity).HasMaxLength(10);
            entity.Property(e => e.SerialPortType).HasMaxLength(50);
            entity.Property(e => e.StopBits).HasMaxLength(10);
            entity.Property(e => e.Version).HasMaxLength(20);

            entity.HasOne(d => d.Machine).WithMany(p => p.Configurations)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("configuration_ibfk_1");

            entity.HasOne(d => d.Offset).WithMany(p => p.Configurations)
                .HasForeignKey(d => d.OffsetId)
                .HasConstraintName("configuration_ibfk_2");
        });

        modelBuilder.Entity<Line>(entity =>
        {
            entity.HasKey(e => e.LineId).HasName("PRIMARY");

            entity.ToTable("line");

            entity.HasIndex(e => e.LineName, "UX_line_LineName").IsUnique();

            entity.Property(e => e.LineId).HasColumnName("LineID");
            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.LineName).HasMaxLength(128);
        });

        modelBuilder.Entity<Models.Machine>(entity =>
        {
            entity.HasKey(e => e.MachineId).HasName("PRIMARY");

            entity.ToTable("machine");

            entity.HasIndex(e => e.ModelId, "FK_Machine_Model");

            entity.HasIndex(e => e.TypeId, "FK_Machine_Type");

            entity.HasIndex(e => e.LineId, "IX_machine_LineId");

            entity.HasIndex(e => e.ProtocolId, "FK_Machine_Protocol");

            entity.Property(e => e.MachineId).HasColumnName("MachineID");
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.LineId).HasDefaultValueSql("'1'");
            entity.Property(e => e.MachineName).HasMaxLength(50);

            entity.HasOne(d => d.Line).WithMany(p => p.Machines)
                .HasForeignKey(d => d.LineId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Model).WithMany(p => p.Machines)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("FK_Machine_Model");

            entity.HasOne(d => d.Type).WithMany(p => p.Machines)
                .HasForeignKey(d => d.TypeId)
                .HasConstraintName("FK_Machine_Type");

            entity.HasOne(d => d.Protocol).WithMany(p => p.Machines)
                .HasForeignKey(d => d.ProtocolId)
                .HasConstraintName("FK_Machine_Protocol");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("PRIMARY");

            entity.ToTable("model");

            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.Model1)
                .HasMaxLength(50)
                .HasColumnName("Model");
        });

        modelBuilder.Entity<Offset>(entity =>
        {
            entity.HasKey(e => e.OffsetId).HasName("PRIMARY");

            entity.ToTable("offset");

            entity.HasIndex(e => e.MachineId, "MachineId");

            entity.Property(e => e.OffsetX).HasColumnName("offsetX");
            entity.Property(e => e.OffsetY).HasColumnName("offsetY");
            entity.Property(e => e.OffsetZ).HasColumnName("offsetZ");

            entity.HasOne(d => d.Machine).WithMany(p => p.Offsets)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("offset_ibfk_1");
        });

        modelBuilder.Entity<Models.Type>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity.ToTable("type");

            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.Type1)
                .HasMaxLength(50)
                .HasColumnName("Type");
        });

        modelBuilder.Entity<Protocol>(entity =>
        {
            entity.HasKey(e => e.ProtocolId).HasName("PRIMARY");

            entity.ToTable("protocol");

            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.ProtocolName).HasMaxLength(50);
        });

        modelBuilder.Entity<Upload>(entity =>
        {
            entity.HasKey(e => e.UploadId).HasName("PRIMARY");

            entity.ToTable("upload");

            entity.HasIndex(e => e.ConfigId, "ConfigId");

            entity.Property(e => e.Operator).HasMaxLength(100);
            entity.Property(e => e.UploadDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.Config).WithMany(p => p.Uploads)
                .HasForeignKey(d => d.ConfigId)
                .HasConstraintName("upload_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
