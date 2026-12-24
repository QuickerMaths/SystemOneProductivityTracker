using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;

namespace SystemOneProductivityTracker.Infrastructure.Persistence;

public sealed class SystemOneProductivityTrackerDbContext : IdentityDbContext<IdentityUser>
{
    public SystemOneProductivityTrackerDbContext(
        DbContextOptions<SystemOneProductivityTrackerDbContext> options) : base(options)
    {
    }

    public DbSet<ActivitySession> ActivitySessions => Set<ActivitySession>();
    public DbSet<AppCategory> AppCategories => Set<AppCategory>();
    public DbSet<BlockEvent> BlockEvents => Set<BlockEvent>();
    public DbSet<PlannedBlock> PlannedBlocks => Set<PlannedBlock>();
    public DbSet<PlannedBlockDay> PlannedBlockDays => Set<PlannedBlockDay>();
    public DbSet<TrackedApp> TrackedApps => Set<TrackedApp>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(SystemOneProductivityTrackerDbContext).Assembly);
    }
}

internal sealed class ActivitySessionConfiguration : IEntityTypeConfiguration<ActivitySession>
{
    public void Configure(EntityTypeBuilder<ActivitySession> builder)
    {
        builder.HasKey(e => e.ActivitySessionId);

        builder
            .Property(e => e.ActivitySessionId)
            .HasMaxLength(36);

        builder.Property(e => e.WindowTitle)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(e => e.StartedAt)
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();

        builder.Property(e => e.EndedAt)
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();

        builder.Property(e => e.DurationSeconds)
            .HasComputedColumnSql("DATEDIFF(SECOND, [StartedAt], [EndedAt])", stored: true);

        builder.HasOne(e => e.TrackedApp)
            .WithMany(app => app.ActivitySessions)
            .HasForeignKey(e => e.TrackedAppId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.StartedAt });
    }
}

internal sealed class TrackedAppConfiguration : IEntityTypeConfiguration<TrackedApp>
{
    public void Configure(EntityTypeBuilder<TrackedApp> builder)
    {
        builder.HasKey(e => e.TrackedAppId);

        builder
            .Property(e => e.TrackedAppId)
            .HasMaxLength(36);

        builder.Property(e => e.ProcessName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.DisplayName)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(e => e.IsAlwaysAllowed)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.CategorySource)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(e => e.CategoryConfidence)
            .IsRequired(false);

        builder.HasOne(e => e.AppCategory)
            .WithMany(c => c.TrackedApps)
            .HasForeignKey(e => e.AppCategoryId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.ProcessName })
            .IsUnique();
    }
}

internal sealed class AppCategoryConfiguration : IEntityTypeConfiguration<AppCategory>
{
    public void Configure(EntityTypeBuilder<AppCategory> builder)
    {
        builder.HasKey(e => e.AppCategoryId);

        builder
            .Property(e => e.AppCategoryId)
            .HasMaxLength(36);

        builder.Property(e => e.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.IsProductive)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.ColorHex)
            .HasMaxLength(7)
            .HasDefaultValue("#3B82F6")
            .IsRequired();

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false);

        builder.HasData(
            Seed("00000000-0000-0000-0000-000000000001", "Programowanie", true, "#3B82F6"),
            Seed("00000000-0000-0000-0000-000000000002", "Nauka", true, "#10B981"),
            Seed("00000000-0000-0000-0000-000000000003", "Biuro", true, "#6366F1"),
            Seed("00000000-0000-0000-0000-000000000004", "Komunikacja", false, "#F59E0B"),
            Seed("00000000-0000-0000-0000-000000000005", "Przeglądarka", false, "#06B6D4"),
            Seed("00000000-0000-0000-0000-000000000006", "Gry", false, "#EF4444"),
            Seed("00000000-0000-0000-0000-000000000007", "Rozrywka", false, "#EC4899"),
            Seed("00000000-0000-0000-0000-000000000008", "System", false, "#6B7280"),
            Seed("00000000-0000-0000-0000-000000000009", "Inne", false, "#9CA3AF"));
    }

    private static object Seed(string id, string name, bool productive, string color) => new
    {
        AppCategoryId = id,
        Name = name,
        IsProductive = productive,
        ColorHex = color
    };
}

internal sealed class BlockEventConfiguration : IEntityTypeConfiguration<BlockEvent>
{
    public void Configure(EntityTypeBuilder<BlockEvent> builder)
    {
        builder.HasKey(e => e.BlockEventId);

        builder
            .Property(e => e.BlockEventId)
            .HasMaxLength(36);

        builder.Property(e => e.OccurredAt)
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();

        builder.Property(e => e.NotificationShown)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.OccurredAt });

        builder.Property(e => e.ActionType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.HasOne(e => e.PlannedBlock)
            .WithMany(b => b.BlockEvents)
            .HasForeignKey(e => e.PlannedBlockId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasOne(e => e.TrackedApp)
            .WithMany()
            .HasForeignKey(e => e.TrackedAppId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}

internal sealed class PlannedBlockConfiguration : IEntityTypeConfiguration<PlannedBlock>
{
    public void Configure(EntityTypeBuilder<PlannedBlock> builder)
    {
        builder.HasKey(e => e.PlannedBlockId);

        builder
            .Property(e => e.PlannedBlockId)
            .HasMaxLength(36);

        builder.Property(e => e.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(450);

        builder.Property(e => e.StartDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.StartTime)
            .HasColumnType("time(0)")
            .IsRequired();

        builder.Property(e => e.EndTime)
            .HasColumnType("time(0)")
            .IsRequired();

        builder.Property(e => e.RecurrenceType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(RecurrenceType.None)
            .IsRequired();

        builder.Property(e => e.RepeatUntil)
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.StrictMode)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PlannedBlocks_Times", "[StartTime] <> [EndTime]");
            t.HasCheckConstraint("CK_PlannedBlocks_RecurrenceType",
                "[RecurrenceType] IN ('None', 'Daily', 'Weekly')");
            t.HasCheckConstraint("CK_PlannedBlocks_RepeatUntil",
                "[RepeatUntil] IS NULL OR ([RecurrenceType] <> 'None' AND [RepeatUntil] >= [StartDate])");
        });

        builder.HasMany(e => e.Days)
            .WithOne(d => d.PlannedBlock)
            .HasForeignKey(d => d.PlannedBlockId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.AllowedCategories)
            .WithMany(category => category.PlannedBlocks);

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}

internal sealed class PlannedBlockDayConfiguration : IEntityTypeConfiguration<PlannedBlockDay>
{
    public void Configure(EntityTypeBuilder<PlannedBlockDay> builder)
    {
        builder.HasKey(e => new { e.PlannedBlockId, e.DayOfWeek });

        builder.Property(e => e.PlannedBlockId)
            .HasMaxLength(36);

        builder.Property(e => e.DayOfWeek)
            .HasConversion<byte>()
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_PlannedBlockDays_DayOfWeek", "[DayOfWeek] BETWEEN 0 AND 6"));
    }
}