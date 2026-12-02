using Bookings.Application.Bookings.DTOs;
using Bookings.Application.Bookings.DTOs.Response;
using Bookings.Domain.Entities;

namespace Bookings.Application.Bookings.Interfaces;

public interface IBookingRepository
{
    
    Task<Booking?> GetByIdAsync(Guid id);
    Task<Booking> AddAsync(BookingDetails details);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Booking booking);
    Task<IReadOnlyList<Booking>> GetAllAsync(Guid? customerId = null);
    Task<BookingDetails?> GetBookingDetailsAsync(Guid id);
    Task<bool> IsAnyEmployeeBookedAsync(List<Guid> employeeIds, DateTime startsAt, DateTime endsAt, Guid? excludeBookingId = null);
    Task<bool> TryAssignServiceAsync(Guid bookingId, Guid serviceId, Guid employeeId);
    Task<bool> TryReleaseServiceAsync(Guid bookingId, Guid serviceId, Guid employeeId);
    Task<IReadOnlyList<OpenAssignmentResponse>> GetOpenAssignmentsAsync(string? title, DateTime now);
    Task<IReadOnlyList<MyAssignmentResponse>> GetAssignmentsForEmployeeAsync(Guid employeeId);
    Task AddTimeEntryAsync(TimeEntry entry);
    Task<decimal> GetReportedHoursAsync(Guid employeeId, DateOnly workDate);
    Task<IReadOnlyList<TimeEntry>> GetTimeEntriesForBookingAsync(Guid bookingId);
    Task<bool> TryFinishServiceAsync(Guid bookingId, Guid serviceId, Guid employeeId, DateTime finishedAt);
    Task<bool> TryReopenServiceAsync(Guid bookingId, Guid serviceId, Guid employeeId);
    Task<IReadOnlyList<EmployeeTimeEntryResponse>> GetTimeEntriesForEmployeeAsync(Guid employeeId, DateOnly fromDate, DateOnly toDate);
    Task<TimeEntryDetails?> GetTimeEntryDetailsAsync(Guid entryId);
    Task SaveChangesAsync();
    Task DeleteTimeEntryAsync(TimeEntry entry);
    Task<IReadOnlyList<HoursSummaryResponse>> GetHoursSummaryAsync(DateOnly fromDate, DateOnly toDate);
    Task<bool> TryRemoveServiceAsync(Guid bookingId, Guid serviceId);
}
