namespace Bookings.Application.Bookings.DTOs.Request;

public class AdminUpdateTimeEntryRequest
{
    public required DateOnly WorkDate { get; set; }
    public required decimal Hours { get; set; }
    public string? Note { get; set; }
}
