using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database.Converters;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Database;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ApiToken> ApiTokens => Set<ApiToken>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceLog> DeviceLogs => Set<DeviceLog>();
    public DbSet<QuickCycle> QuickCycles => Set<QuickCycle>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<DayPlan> DayPlans => Set<DayPlan>();
    public DbSet<App> Apps => Set<App>();
    public DbSet<AppDataCache> AppDataCaches => Set<AppDataCache>();
    public DbSet<Render> Renders => Set<Render>();
    public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<UserId>().HaveConversion<UserIdConverter>();
        configurationBuilder.Properties<ApiTokenId>().HaveConversion<ApiTokenIdConverter>();
        configurationBuilder.Properties<DeviceId>().HaveConversion<DeviceIdConverter>();
        configurationBuilder.Properties<DeviceLogId>().HaveConversion<DeviceLogIdConverter>();
        configurationBuilder.Properties<QuickCycleId>().HaveConversion<QuickCycleIdConverter>();
        configurationBuilder.Properties<QuickCycleViewId>().HaveConversion<QuickCycleViewIdConverter>();
        configurationBuilder.Properties<ScheduleId>().HaveConversion<ScheduleIdConverter>();
        configurationBuilder.Properties<ScheduleDayId>().HaveConversion<ScheduleDayIdConverter>();
        configurationBuilder.Properties<DayPlanId>().HaveConversion<DayPlanIdConverter>();
        configurationBuilder.Properties<BlockId>().HaveConversion<BlockIdConverter>();
        configurationBuilder.Properties<SlideId>().HaveConversion<SlideIdConverter>();
        configurationBuilder.Properties<SlideViewId>().HaveConversion<SlideViewIdConverter>();
        configurationBuilder.Properties<AppId>().HaveConversion<AppIdConverter>();
        configurationBuilder.Properties<ViewId>().HaveConversion<ViewIdConverter>();
        configurationBuilder.Properties<AppSecretId>().HaveConversion<AppSecretIdConverter>();
        configurationBuilder.Properties<AppDataCacheId>().HaveConversion<AppDataCacheIdConverter>();
        configurationBuilder.Properties<RenderId>().HaveConversion<RenderIdConverter>();
        configurationBuilder.Properties<SystemSettingsId>().HaveConversion<SystemSettingsIdConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
