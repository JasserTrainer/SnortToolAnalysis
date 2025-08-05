using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SnortToolAnalysis.Models
{
    public partial class SnortAnalysisToolContext : DbContext
    {
        public SnortAnalysisToolContext()
        {
        }

        public SnortAnalysisToolContext(DbContextOptions<SnortAnalysisToolContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Record> Records { get; set; } = null!;
        public virtual DbSet<Report> Reports { get; set; } = null!;
        public virtual DbSet<ReportRedord> ReportRedords { get; set; } = null!;
        public virtual DbSet<SourceFile> SourceFiles { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<Verification> Verifications { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=JASSER\\SQLEXPRESS;Database=SnortAnalysisTool;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Record>(entity =>
            {
                entity.ToTable("Record");

                entity.Property(e => e.Date)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DestintationIp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DestintationIP");

                entity.Property(e => e.Ipv4).HasColumnName("IPV4");

                entity.Property(e => e.Ipv6).HasColumnName("IPV6");

                entity.Property(e => e.Protocol)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SourceIp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SourceIP");

                entity.HasOne(d => d.SourceFile)
                    .WithMany(p => p.Records)
                    .HasForeignKey(d => d.SourceFileId)
                    .HasConstraintName("FK_Record_SourceFile");
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasKey(e => e.ReportFileId);

                entity.ToTable("Report");

                entity.Property(e => e.GeneratedReportDate).HasColumnType("datetime");

                entity.HasOne(d => d.SourceFile)
                    .WithMany(p => p.Reports)
                    .HasForeignKey(d => d.SourceFileId)
                    .HasConstraintName("FK_Report_SourceFile");
            });

            modelBuilder.Entity<ReportRedord>(entity =>
            {
                entity.HasKey(e => e.ReportRecordId);

                entity.ToTable("ReportRedord");

                entity.Property(e => e.DestintationIp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DestintationIP");

                entity.Property(e => e.Note)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Protocol)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SourceIp)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SourceIP");

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportRedords)
                    .HasForeignKey(d => d.ReportId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ReportRedord_Report");
            });

            modelBuilder.Entity<SourceFile>(entity =>
            {
                entity.ToTable("SourceFile");

                entity.Property(e => e.AddDate).HasColumnType("datetime");

                entity.Property(e => e.Resona)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SourceFilePath)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.SourceFiles)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_SourceFile_User");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Iv)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("IV");

                entity.Property(e => e.Key)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Password)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Username)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Verification>(entity =>
            {
                entity.HasKey(e => e.VerificationCodeid);

                entity.ToTable("Verification");

                entity.Property(e => e.Code).HasColumnName("code");

                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("email");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
