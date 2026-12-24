namespace AddisEats.Api.Services;

public class CapturingClock : IClock
{
    private readonly DateTime _capturedAt = DateTime.UtcNow;

    public DateTime UtcNow => _capturedAt;
}