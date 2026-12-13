using EinkTerminal.Domain.Identity;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Platform;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EinkTerminal.Infrastructure.Database.Converters;

public sealed class UserIdConverter() : ValueConverter<UserId, Guid>(id => id.Value, value => new UserId(value));

public sealed class ApiTokenIdConverter() : ValueConverter<ApiTokenId, Guid>(id => id.Value, value => new ApiTokenId(value));

public sealed class DeviceIdConverter() : ValueConverter<DeviceId, Guid>(id => id.Value, value => new DeviceId(value));

public sealed class DeviceLogIdConverter() : ValueConverter<DeviceLogId, Guid>(id => id.Value, value => new DeviceLogId(value));

public sealed class QuickCycleIdConverter() : ValueConverter<QuickCycleId, Guid>(id => id.Value, value => new QuickCycleId(value));

public sealed class QuickCycleViewIdConverter() : ValueConverter<QuickCycleViewId, Guid>(id => id.Value, value => new QuickCycleViewId(value));

public sealed class ScheduleIdConverter() : ValueConverter<ScheduleId, Guid>(id => id.Value, value => new ScheduleId(value));

public sealed class ScheduleDayIdConverter() : ValueConverter<ScheduleDayId, Guid>(id => id.Value, value => new ScheduleDayId(value));

public sealed class DayPlanIdConverter() : ValueConverter<DayPlanId, Guid>(id => id.Value, value => new DayPlanId(value));

public sealed class BlockIdConverter() : ValueConverter<BlockId, Guid>(id => id.Value, value => new BlockId(value));

public sealed class SlideIdConverter() : ValueConverter<SlideId, Guid>(id => id.Value, value => new SlideId(value));

public sealed class SlideViewIdConverter() : ValueConverter<SlideViewId, Guid>(id => id.Value, value => new SlideViewId(value));

public sealed class AppIdConverter() : ValueConverter<AppId, Guid>(id => id.Value, value => new AppId(value));

public sealed class ViewIdConverter() : ValueConverter<ViewId, Guid>(id => id.Value, value => new ViewId(value));

public sealed class AppSecretIdConverter() : ValueConverter<AppSecretId, Guid>(id => id.Value, value => new AppSecretId(value));

public sealed class AppDataCacheIdConverter() : ValueConverter<AppDataCacheId, Guid>(id => id.Value, value => new AppDataCacheId(value));

public sealed class RenderIdConverter() : ValueConverter<RenderId, Guid>(id => id.Value, value => new RenderId(value));

public sealed class SystemSettingsIdConverter() : ValueConverter<SystemSettingsId, Guid>(id => id.Value, value => new SystemSettingsId(value));
