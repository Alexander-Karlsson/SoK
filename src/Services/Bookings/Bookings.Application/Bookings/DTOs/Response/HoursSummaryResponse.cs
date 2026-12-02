namespace Bookings.Application.Bookings.DTOs.Response;

public record HoursSummaryResponse(Guid EmployeeId, Guid CustomerId, decimal Hours);
