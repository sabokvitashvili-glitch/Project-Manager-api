using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RPT1.Models;

public partial class Rpts1Context : DbContext
{
    public Rpts1Context()
    {
    }

    public Rpts1Context(DbContextOptions<Rpts1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProject> UserProjects { get; set; }

    public virtual DbSet<UserStatus> UserStatuses { get; set; }

    public virtual DbSet<UserTask> UserTasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-RCJ3N3GU\\SQLEXPRESS;Database=RPTS1;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Premissi__3214EC27499EF7F8");

            entity.ToTable("Permission");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.PcDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("PC_Dttm");
            entity.Property(e => e.StatusId).HasColumnName("Status_Id");
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.Status).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Premissio__Statu__5CD6CB2B");

            entity.HasOne(d => d.User).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Premissio__PC_Dt__5BE2A6F2");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC2752AB241F");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.PrCDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("PrC_Dttm");
            entity.Property(e => e.PrName).HasMaxLength(50);
            entity.Property(e => e.PrStatus).HasMaxLength(15);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Refresh___3214EC277D181FCD");

            entity.ToTable("Refresh_Token");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.RToken)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("R_Token");
            entity.Property(e => e.RfsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Rfs_Dttm");
            entity.Property(e => e.UsId).HasColumnName("Us_Id");

            entity.HasOne(d => d.Us).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UsId)
                .HasConstraintName("FK__Refresh_T__Us_Id__2BFE89A6");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tasks__3214EC075A430316");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TskName)
                .HasMaxLength(50)
                .HasColumnName("Tsk_Name");
            entity.Property(e => e.TskStatus)
                .HasMaxLength(15)
                .HasColumnName("Tsk_Status");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC27C3BFEB0F");

            entity.ToTable("User");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.CDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("C_Dttm");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(75);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("visitor");
        });

        modelBuilder.Entity<UserProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User_Pro__3214EC075998D754");

            entity.ToTable("User_Project");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PrId).HasColumnName("Pr_Id");
            entity.Property(e => e.UsId).HasColumnName("Us_Id");

            entity.HasOne(d => d.Pr).WithMany(p => p.UserProjects)
                .HasForeignKey(d => d.PrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Proj__Us_Id__73BA3083");

            entity.HasOne(d => d.Us).WithMany(p => p.UserProjects)
                .HasForeignKey(d => d.UsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Proj__Us_Id__74AE54BC");
        });

        modelBuilder.Entity<UserStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User_Sta__3214EC27ABFFF915");

            entity.ToTable("User_Status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("ROLE");
        });

        modelBuilder.Entity<UserTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User_Tas__3214EC271688AC03");

            entity.ToTable("User_Task");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("ID");
            entity.Property(e => e.TskId).HasColumnName("Tsk_Id");
            entity.Property(e => e.TskPrId).HasColumnName("Tsk_Pr_Id");
            entity.Property(e => e.TskUsId).HasColumnName("Tsk_Us_Id");

            entity.HasOne(d => d.Tsk).WithMany(p => p.UserTasks)
                .HasForeignKey(d => d.TskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserTask_Task");

            entity.HasOne(d => d.TskPr).WithMany(p => p.UserTasks)
                .HasForeignKey(d => d.TskPrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Task__Tsk_P__7C4F7684");

            entity.HasOne(d => d.TskUs).WithMany(p => p.UserTasks)
                .HasForeignKey(d => d.TskUsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserTask_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
