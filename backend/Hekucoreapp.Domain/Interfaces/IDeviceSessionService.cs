using Hekucoreapp.Domain.Models;

namespace Hekucoreapp.Domain.Interfaces;

public interface IDeviceSessionService
{
    // Call only after checking who the user is.
    Task<AuthResult> StartAsync(string userId, string deviceName);
    Task<AuthResult> RefreshAsync(string refreshToken);
    Task<IReadOnlyList<DeviceSessionResult>> GetActiveAsync(string userId);
    Task RevokeAsync(string userId, Guid sessionId);
}
