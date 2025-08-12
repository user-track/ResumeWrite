using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ResumeWrite.Client.Data;

public partial class ResumeContext : DbContext
{
    public ResumeContext()
    {
    }

    public ResumeContext(DbContextOptions<ResumeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<InterviewPanel> InterviewPanels { get; set; }

    public virtual DbSet<Resume> Resumes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ResumeDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
        
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Company");

            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.CompanyName).HasMaxLength(50);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.EmailPasswd).HasMaxLength(50);
            entity.Property(e => e.EmailSmtp).HasMaxLength(50);
            entity.Property(e => e.EmailUname).HasMaxLength(50);
        });

        modelBuilder.Entity<InterviewPanel>(entity =>
        {
            entity.ToTable("InterviewPanel");

            entity.Property(e => e.InterviewPanelId).HasColumnName("InterviewPanelID");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyID");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.InterviewDescription).HasMaxLength(50);
            entity.Property(e => e.InterviewFrom).HasColumnType("datetime");
            entity.Property(e => e.InterviewTo).HasColumnType("datetime");
        });

        modelBuilder.Entity<Resume>(entity =>
        {
            entity.Property(e => e.Dob).HasColumnName("DOB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
