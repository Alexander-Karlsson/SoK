public record EmployeeTimeEntryResponse(
    Guid Id,
    Guid BookingId,
    DateTime BookingStartsAt,
    Guid ServiceId,
    string ServiceName,
    DateOnly WorkDate,
    decimal Hours,
    string? Note,
    bool IsLocked
    );