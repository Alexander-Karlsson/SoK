using Bookings.Domain.Entities;

namespace Bookings.Application.Bookings.DTOs;

public record TimeEntryDetails(TimeEntry Entry, BookingService Service, Booking Booking);
