namespace Hekucoreapp.Application.DTOs;

public class GoogleAuthDto
{
    public string IdToken { get; set; } = string.Empty;
    // Sent by the mobile app only: the phone then stays signed in, see DeviceSession.
    public string? DeviceName { get; set; }
}
