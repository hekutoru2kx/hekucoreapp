namespace Hekucoreapp.Domain.Models;

public record DeviceSessionResult(Guid Id, string DeviceName, DateTime CreatedAt, DateTime LastUsedAt);
