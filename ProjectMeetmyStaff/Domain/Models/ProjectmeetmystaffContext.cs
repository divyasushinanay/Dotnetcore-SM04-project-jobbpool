using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Domain.Models;

public partial class ProjectmeetmystaffContext : DbContext
{
    public ProjectmeetmystaffContext()
    {
    }

    public ProjectmeetmystaffContext(DbContextOptions<ProjectmeetmystaffContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<AuthUser> AuthUsers { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCategory> ServiceCategories { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    public virtual DbSet<WorkerSkill> WorkerSkills { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-OCRVL9PG;Initial Catalog=projectmeetmystaff;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__Admin__4A311D2F977C85B0");

            entity.ToTable("Admin");

            entity.HasIndex(e => e.Email, "UQ__Admin__A9D1053493F76F6F").IsUnique();

            entity.Property(e => e.AdminId)
                .ValueGeneratedNever()
                .HasColumnName("Admin_id");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);

            entity.HasOne(d => d.UidNavigation).WithMany(p => p.Admins)
                .HasForeignKey(d => d.Uid)
                .HasConstraintName("FK__Admin__Uid__3B75D760");
        });

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.HasKey(e => e.Uid).HasName("PK__AuthUser__C5B69A4A2BE2D602");

            entity.ToTable("AuthUser");

            entity.HasIndex(e => e.Email, "UQ__AuthUser__A9D10534FD475643").IsUnique();

            entity.Property(e => e.Uid).ValueGeneratedNever();
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CId).HasName("PK__Customer__A9FAE80A8BD4CAC6");

            entity.ToTable("Customer");

            entity.HasIndex(e => e.Email, "UQ__Customer__A9D105347DC64802").IsUnique();

            entity.Property(e => e.CId)
                .ValueGeneratedNever()
                .HasColumnName("C_id");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .HasColumnName("Phone_no");

            entity.HasOne(d => d.UidNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.Uid)
                .HasConstraintName("FK__Customer__Uid__44FF419A");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.SId).HasName("PK__Services__2F3684F4F6B20A64");

            entity.Property(e => e.SId)
                .ValueGeneratedNever()
                .HasColumnName("s_id");
            entity.Property(e => e.CId).HasColumnName("C_id");
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.ServiceName)
                .HasMaxLength(100)
                .HasColumnName("Service_name");
            entity.Property(e => e.WorkerId).HasColumnName("Worker_id");

            entity.HasOne(d => d.CIdNavigation).WithMany(p => p.Services)
                .HasForeignKey(d => d.CId)
                .HasConstraintName("FK__Services__C_id__4CA06362");

            entity.HasOne(d => d.Worker).WithMany(p => p.Services)
                .HasForeignKey(d => d.WorkerId)
                .HasConstraintName("FK__Services__Worker__4BAC3F29");
        });

        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Service___6DB28136DC6E56C1");

            entity.ToTable("Service_category");

            entity.HasIndex(e => e.CategoryName, "UQ__Service___871F43436A4A3095").IsUnique();

            entity.Property(e => e.CategoryId)
                .ValueGeneratedNever()
                .HasColumnName("Category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("Category_name");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("PK__Skill__B4AAE6884C7CC3DD");

            entity.ToTable("Skill");

            entity.HasIndex(e => e.Name, "UQ__Skill__737584F67969CBE1").IsUnique();

            entity.Property(e => e.SkillId)
                .ValueGeneratedNever()
                .HasColumnName("Skill_id");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.WorkerId).HasName("PK__Worker__F35D9BFC6F1B8117");

            entity.ToTable("Worker");

            entity.HasIndex(e => e.Email, "UQ__Worker__A9D10534D40A858B").IsUnique();

            entity.Property(e => e.WorkerId)
                .ValueGeneratedNever()
                .HasColumnName("Worker_id");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IdProof)
                .HasMaxLength(255)
                .HasColumnName("Id_proof");
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(20)
                .HasColumnName("Phone_no");
            entity.Property(e => e.Photo).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.UidNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.Uid)
                .HasConstraintName("FK__Worker__Uid__48CFD27E");
        });

        modelBuilder.Entity<WorkerSkill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Worker_s__3214EC07678289DC");

            entity.ToTable("Worker_skill");

            entity.HasIndex(e => new { e.WorkerId, e.SkillId }, "UQ__Worker_s__68173595453414BE").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SkillId).HasColumnName("Skill_id");
            entity.Property(e => e.WorkerId).HasColumnName("Worker_id");

            entity.HasOne(d => d.Skill).WithMany(p => p.WorkerSkills)
                .HasForeignKey(d => d.SkillId)
                .HasConstraintName("FK__Worker_sk__Skill__5070F446");

            entity.HasOne(d => d.Worker).WithMany(p => p.WorkerSkills)
                .HasForeignKey(d => d.WorkerId)
                .HasConstraintName("FK__Worker_sk__Worke__5165187F");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
