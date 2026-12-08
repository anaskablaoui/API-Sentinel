using System;
using System.Collections.Generic;
using APiSentinel.Models;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Data;

public partial class ApiMonitoringContext : DbContext
{
    public ApiMonitoringContext(DbContextOptions<ApiMonitoringContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Api> Apis { get; set; }

    public virtual DbSet<ApiKey> ApiKeys { get; set; }

    public virtual DbSet<ApiRequest> ApiRequests { get; set; }

    public virtual DbSet<ApiResponse> ApiResponses { get; set; }

    public virtual DbSet<Apiendpoint> Apiendpoints { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AppEnvironment> Environments { get; set; }

    public virtual DbSet<ExecutionResult> ExecutionResults { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<MonitoringConfiguration> MonitoringConfigurations { get; set; }

    public virtual DbSet<MonitoringReport> MonitoringReports { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Api>(entity =>
        {
            entity.HasOne(d => d.Organization).WithMany(p => p.Apis).HasConstraintName("FK_API_Organization");

            entity.HasOne(d => d.Project).WithMany(p => p.Apis).HasConstraintName("FK_API_Project");
        });

        modelBuilder.Entity<ApiKey>(entity =>
        {
            entity.HasOne(d => d.Organization).WithMany(p => p.ApiKeys).HasConstraintName("FK_ApiKey_Organization");
        });

        modelBuilder.Entity<ApiRequest>(entity =>
        {
            entity.HasOne(d => d.Endpoint).WithMany(p => p.ApiRequests)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ApiRequest_APIEndpoint");

            entity.HasOne(d => d.Environment).WithMany(p => p.ApiRequests).HasConstraintName("FK_ApiRequest_Environment");
        });

        modelBuilder.Entity<ApiResponse>(entity =>
        {
            entity.Property(e => e.ExecutionResultId).ValueGeneratedNever();

            entity.HasOne(d => d.ExecutionResult).WithOne(p => p.ApiResponse).HasConstraintName("FK_ApiResponse_ExecutionResult");
        });

        modelBuilder.Entity<Apiendpoint>(entity =>
        {
            entity.HasOne(d => d.Api).WithMany(p => p.Apiendpoints).HasConstraintName("FK_APIEndpoint_API");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(sysutcdatetime())", "DF_AuditLog_Timestamp");

            entity.HasOne(d => d.Organization).WithMany(p => p.AuditLogs).HasConstraintName("FK_AuditLog_Organization");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_AuditLog_User");
        });

        modelBuilder.Entity<AppEnvironment>(entity =>
        {
            entity.HasOne(d => d.Project).WithMany(p => p.Environments).HasConstraintName("FK_Environment_Project");
        });

        modelBuilder.Entity<ExecutionResult>(entity =>
        {
            entity.Property(e => e.ExecutionDate).HasDefaultValueSql("(sysutcdatetime())", "DF_ExecutionResult_ExecutionDate");

            entity.HasOne(d => d.ApiRequest).WithMany(p => p.ExecutionResults).HasConstraintName("FK_ExecutionResult_ApiRequest");

            entity.HasOne(d => d.MonitoringConfiguration).WithMany(p => p.ExecutionResults).HasConstraintName("FK_ExecutionResult_MonitoringConfiguration");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.Property(e => e.Currency)
                .IsFixedLength()
                .HasDefaultValue("EUR", "DF_Invoice_Currency");
            entity.Property(e => e.IssuedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Invoice_IssuedAt");
            entity.Property(e => e.Status).HasDefaultValue("PENDING", "DF_Invoice_Status");

            entity.HasOne(d => d.Subscription).WithMany(p => p.Invoices).HasConstraintName("FK_Invoice_Subscription");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.Property(e => e.JoinedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Membership_JoinedAt");
            entity.Property(e => e.Role).HasDefaultValue("VIEWER", "DF_Membership_Role");

            entity.HasOne(d => d.Organization).WithMany(p => p.Memberships).HasConstraintName("FK_Membership_Organization");

            entity.HasOne(d => d.User).WithMany(p => p.Memberships).HasConstraintName("FK_Membership_User");
        });

        modelBuilder.Entity<MonitoringConfiguration>(entity =>
        {
            entity.Property(e => e.Enabled).HasDefaultValue(true, "DF_MonitoringConfiguration_Enabled");
            entity.Property(e => e.ExpectedStatus).HasDefaultValue(200, "DF_MonitoringConfiguration_ExpectedStatus");

            entity.HasOne(d => d.ApiRequest).WithMany(p => p.MonitoringConfigurations).HasConstraintName("FK_MonitoringConfiguration_ApiRequest");
        });

        modelBuilder.Entity<MonitoringReport>(entity =>
        {
            entity.HasOne(d => d.MonitoringConfiguration).WithMany(p => p.MonitoringReports).HasConstraintName("FK_MonitoringReport_MonitoringConfiguration");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Organization_CreatedAt");
            entity.Property(e => e.Status).HasDefaultValue("ACTIVE", "DF_Organization_Status");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasOne(d => d.Organization).WithMany(p => p.Projects).HasConstraintName("FK_Project_Organization");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasIndex(e => e.ExternalSubId, "UX_Subscription_ExternalSubId")
                .IsUnique()
                .HasFilter("([ExternalSubId] IS NOT NULL)");

            entity.Property(e => e.Status).HasDefaultValue("ACTIVE", "DF_Subscription_Status");

            entity.HasOne(d => d.Organization).WithMany(p => p.Subscriptions).HasConstraintName("FK_Subscription_Organization");

            entity.HasOne(d => d.Plan).WithMany(p => p.Subscriptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subscription_Plan");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_User_IsActive");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
