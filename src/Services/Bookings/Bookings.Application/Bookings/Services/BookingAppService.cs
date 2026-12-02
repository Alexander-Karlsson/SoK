using Bookings.Application.Bookings.DTOs;
using Bookings.Application.Bookings.DTOs.Invoices;
using Bookings.Application.Bookings.DTOs.Request;
using Bookings.Application.Bookings.DTOs.Response;
using Bookings.Application.Bookings.Interfaces;
using Bookings.Application.Bookings.Mappings;
using Bookings.Application.Bookings.Validation;
using Bookings.Domain.Entities;
using Bookings.Domain.Enums;

namespace Bookings.Application.Bookings.Services;

public class BookingAppService(IBookingRepository repo, IMachineRepository machineRepo, IBusinessServiceRepository serviceRepo, IInvoiceClient invoiceClient)
{

    public async Task<BookingDetails> CreateBookingAsync(CreateBookingRequest request)
    {
        BookingValidation.ValidateCreate(request);

        var endsAt = request.EndsAt ?? request.StartsAt.AddDays(BookingValidation.MaxRentalDays);

        var booking = new Booking
        {
            CreatedAt = DateTime.UtcNow,
            StartsAt = request.StartsAt,
            EndsAt = endsAt,
            CustomerId = request.CustomerId,
            ProjectId = request.ProjectId
        };

        var employees = request.EmployeeIds
            .Distinct()
            .Select(id => new BookingEmployee { BookingId = booking.Id, EmployeeId = id })
            .ToList();

        var services = await BuildServicesAsync(booking.Id, request.Services);

        var machines = await BuildMachinesAsync(booking.Id, request.Machines);

        if (request.Machines.Count > 0 &&
            await machineRepo.IsAnyBookedAsync(request.Machines.Select(m => m.MachineId).ToList(), request.StartsAt, endsAt))
                throw new InvalidOperationException("En eller flera maskiner är redan bokade under perioden.");

        if (employees.Count > 0 &&
            await repo.IsAnyEmployeeBookedAsync(employees.Select(e => e.EmployeeId).ToList(), request.StartsAt, endsAt))
                throw new InvalidOperationException("En eller flera anställda är redan bokade under perioden.");

        var details = new BookingDetails(booking, employees, services, machines);
        await repo.AddAsync(details);

        return details;
    }

    public async Task<bool> UpdateBookingAsync(Guid id, UpdateBookingRequest request)
    {
        BookingValidation.ValidateUpdate(request);

        var booking = await repo.GetByIdAsync(id);

        if (booking is null)
            return false;

        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Completed)
            throw new InvalidOperationException("En avbokad eller avslutad bokning kan inte ändras.");

        var endsAt = request.EndsAt ?? request.StartsAt.AddDays(BookingValidation.MaxRentalDays);

        var details = await repo.GetBookingDetailsAsync(id);

        BookingValidation.ValidateServiceHours(request.StartsAt, endsAt, details!.Services.Select(s => s.EstimatedHours));

        if (details.Machines.Count > 0 &&
            await machineRepo.IsAnyBookedAsync(details.Machines.Select(m => m.MachineId).ToList(), request.StartsAt, endsAt, id))
                throw new InvalidOperationException("En eller flera maskiner är redan bokade under perioden.");

        if (details.Employees.Count > 0 &&
            await repo.IsAnyEmployeeBookedAsync(details.Employees.Select(e => e.EmployeeId).ToList(), request.StartsAt, endsAt, id))
                throw new InvalidOperationException("En eller flera anställda är redan bokade under perioden.");

        booking.ProjectId = request.ProjectId;
        booking.StartsAt = request.StartsAt;
        booking.EndsAt = endsAt;

        await repo.UpdateAsync(booking);

        return true;
    }
    public async Task<bool> CancelBookingAsync(Guid id)
    {
        var booking = await repo.GetByIdAsync(id);

        if (booking is null)
            return false;

        if (booking.Status == BookingStatus.Completed || booking.InvoiceId is not null)
            throw new InvalidOperationException("En avslutad eller fakturerad bokning kan inte avbokas.");

        booking.Status = BookingStatus.Cancelled;
        await repo.UpdateAsync(booking);

        return true;
    }

    public async Task<bool> DeleteBookingAsync(Guid id)
    {
        var booking = await repo.GetByIdAsync(id);

        if (booking is null)
            return false;

        if (booking.InvoiceId is not null)
            throw new InvalidOperationException("En fakturerad bokning kan inte tas bort.");

        await repo.DeleteAsync(booking);

        return true;
    }

    public async Task<BookingDetails?> GetByIdAsync(Guid id) => await repo.GetBookingDetailsAsync(id);

    public async Task<IReadOnlyList<Booking>> GetAllAsync(Guid? customerId = null) => await repo.GetAllAsync(customerId);

    private async Task<List<BookingMachine>> BuildMachinesAsync(Guid bookingId, List<CreateBookingMachineRequest> requested)
    {
        if (requested.Count == 0)
            return [];

        var catalog = (await machineRepo.GetByIdsAsync(requested.Select(m => m.MachineId)))
            .ToDictionary(m => m.Id);

        var result = new List<BookingMachine>();

        foreach (var m in requested)
        {
            if (!catalog.TryGetValue(m.MachineId, out var machine))
                throw new ArgumentException($"Maskinen {m.MachineId} finns inte.");

            if (machine.IsOutOfService)
                throw new InvalidOperationException($"Maskinen {machine.Name} är ur drift.");

            result.Add(new BookingMachine
            {
                BookingId = bookingId,
                MachineId = machine.Id,
                Name = machine.Name,
                PricePerDay = machine.PricePerDay
            });
        }

        return result;
    }

    private async Task<List<BookingService>> BuildServicesAsync(Guid bookingId, List<CreateBookingServiceRequest> requested)
    {
        if (requested.Count == 0)
            return [];

        var catalog = (await serviceRepo.GetByIdsAsync(requested.Select(s => s.ServiceId)))
            .ToDictionary(s => s.Id);

        var result = new List<BookingService>();

        foreach (var s in requested)
        {
            if (!catalog.TryGetValue(s.ServiceId, out var service))
                throw new ArgumentException($"Tjänsten {s.ServiceId} finns inte.");

            if (!service.IsActive)
                throw new InvalidOperationException($"Tjänsten {service.Name} är inte aktiv.");

            result.Add(new BookingService
            {
                BookingId = bookingId,
                ServiceId = service.Id,
                Name = service.Name,
                EstimatedHours = s.EstimatedHours,
                PricePerHour = service.PricePerHour
            });
        }

        return result;
    }

    public async Task<bool> CompleteBookingAsync(Guid id, CompleteBookingRequest request)
    {
        if (request.TemplateId == Guid.Empty)
            throw new ArgumentException("En fakturamall måste väljas.");

        var booking = await repo.GetByIdAsync(id);

        if (booking is null)
            return false;

        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Completed || booking.InvoiceId is not null)
            throw new InvalidOperationException("Bokningen är redan avslutad, avbokad eller fakturerad.");

        var endsAt = request.EndsAt ?? booking.EndsAt;
        BookingValidation.ValidateDates(booking.StartsAt, endsAt);

        var details = await repo.GetBookingDetailsAsync(id);

        var reportedHours = (await repo.GetTimeEntriesForBookingAsync(id))
            .GroupBy(t => t.BookingServiceId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Hours));

        var lines = BuildInvoiceLines(details!, booking.StartsAt, endsAt, reportedHours);

        if (lines.Count > 0)
        {
            booking.InvoiceId = await invoiceClient.CreateInvoiceAsync(
                new InvoiceRequest(booking.CustomerId, request.TemplateId, lines));
        }

        booking.EndsAt = endsAt;
        booking.Status = BookingStatus.Completed;
        await repo.UpdateAsync(booking);

        return true;
    }

    private static List<InvoiceLineRequest> BuildInvoiceLines(
    BookingDetails details, DateTime startsAt, DateTime endsAt, IReadOnlyDictionary<Guid, decimal> reportedHours)
    {
        var days = (decimal)Math.Ceiling((endsAt - startsAt).TotalDays);

        var machineLines = details.Machines.Select(m =>
            new InvoiceLineRequest(m.Name, days, "Days", m.PricePerDay));

        var serviceLines = details.Services
            .Select(s => new { s.Name, s.PricePerHour, Hours = HoursToInvoice(s, reportedHours) })
            .Where(s => s.Hours > 0)
            .Select(s => new InvoiceLineRequest(s.Name, s.Hours, "Hours", s.PricePerHour));

        return machineLines.Concat(serviceLines).ToList();
    }

    // Rapporterad tid om det finns, annars uppskattningen
    private static decimal HoursToInvoice(BookingService line, IReadOnlyDictionary<Guid, decimal> reportedHours)
        => reportedHours.TryGetValue(line.Id, out var hours) && hours > 0 ? hours : line.EstimatedHours;

    public async Task<bool> TakeServiceAsync(Guid bookingId, Guid serviceId, TakeServiceRequest request)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return false;

        var line = details.Services.FirstOrDefault(s => s.ServiceId == serviceId);

        if (line is null)
            return false;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Bara bokade uppdrag kan tas.");

        if (line.EmployeeId is not null)
            throw new InvalidOperationException("Uppdraget är redan taget.");

        if (!await repo.TryAssignServiceAsync(bookingId, serviceId, request.EmployeeId))
            throw new InvalidOperationException("Uppdraget är redan taget.");

        return true;
    }

    public async Task<bool> ReleaseServiceAsync(Guid bookingId, Guid serviceId, ReleaseServiceRequest request)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return false;

        var line = details.Services.FirstOrDefault(s => s.ServiceId == serviceId);

        if (line is null)
            return false;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Bara bokade uppdrag kan lämnas.");

        if (line.FinishedAt is not null)
            throw new InvalidOperationException("Ett klarmarkerat uppdrag kan inte lämnas.");

        if (line.EmployeeId != request.EmployeeId
            || !await repo.TryReleaseServiceAsync(bookingId, serviceId, request.EmployeeId))
            throw new InvalidOperationException("Uppdraget är inte ditt.");

        return true;
    }

    public async Task<bool> RemoveServiceAsync(Guid bookingId, Guid serviceId)
    {
        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null || !details.Services.Any(s => s.ServiceId == serviceId))
            return false;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Tjänster kan bara tas bort på bokade bokningar.");

        if (details.Services.Count == 1 && details.Machines.Count == 0 && details.Employees.Count == 0)
            throw new InvalidOperationException("Bokningen måste ha minst en tjänst, maskin eller anställd kvar. Avboka den i stället.");

        if (!await repo.TryRemoveServiceAsync(bookingId, serviceId))
            throw new InvalidOperationException("Tjänsten har rapporterad tid. Ta bort tiden först.");

        return true;
    }

    public async Task<bool> FinishServiceAsync(Guid bookingId, Guid serviceId, FinishServiceRequest request)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return false;

        var line = details.Services.FirstOrDefault(s => s.ServiceId == serviceId);

        if (line is null)
            return false;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Bara bokade uppdrag kan klarmarkeras.");

        if (line.EmployeeId != request.EmployeeId)
            throw new InvalidOperationException("Uppdraget är inte ditt.");

        if (line.FinishedAt is not null
            || !await repo.TryFinishServiceAsync(bookingId, serviceId, request.EmployeeId, DateTime.UtcNow))
            throw new InvalidOperationException("Uppdraget är redan klarmarkerat.");

        return true;
    }

    public async Task<bool> ReopenServiceAsync(Guid bookingId, Guid serviceId, ReopenServiceRequest request)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return false;

        var line = details.Services.FirstOrDefault(s => s.ServiceId == serviceId);

        if (line is null)
            return false;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Bokningen är redan avslutad och kan inte ändras.");

        if (line.EmployeeId != request.EmployeeId)
            throw new InvalidOperationException("Uppdraget är inte ditt.");

        if (line.FinishedAt is null
            || !await repo.TryReopenServiceAsync(bookingId, serviceId, request.EmployeeId))
            throw new InvalidOperationException("Uppdraget är inte klarmarkerat.");

        return true;
    }

    public async Task<IReadOnlyList<OpenAssignmentResponse>> GetOpenAssignmentsAsync(string? title)
    => await repo.GetOpenAssignmentsAsync(string.IsNullOrWhiteSpace(title) ? null : title.Trim(), DateTime.UtcNow);

    public async Task<IReadOnlyList<MyAssignmentResponse>> GetAssignmentsForEmployeeAsync(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        return await repo.GetAssignmentsForEmployeeAsync(employeeId);
    }

    public async Task<TimeEntryResponse?> ReportTimeAsync(Guid bookingId, Guid serviceId, ReportTimeRequest request)
    {
        var note = ValidateTimeInput(request.EmployeeId, request.Hours, request.Note);

        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return null;

        var line = details.Services.FirstOrDefault(s => s.ServiceId == serviceId);

        if (line is null)
            return null;

        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Tid kan bara rapporteras på bokade uppdrag.");

        if (line.EmployeeId != request.EmployeeId)
            throw new InvalidOperationException("Bara den som har tagit uppdraget kan rapportera tid.");

        if (line.FinishedAt is not null)
            throw new InvalidOperationException("Uppdraget är klarmarkerat.");

        ValidateWorkDate(details.Booking, request.WorkDate);

        var alreadyReported = await repo.GetReportedHoursAsync(request.EmployeeId, request.WorkDate);

        if (alreadyReported + request.Hours > BookingValidation.MaxHoursPerDay)
            throw new InvalidOperationException($"Den anställda har redan rapporterat {alreadyReported} timmar den dagen.");

        var entry = new TimeEntry
        {
            BookingServiceId = line.Id,
            EmployeeId = request.EmployeeId,
            WorkDate = request.WorkDate,
            Hours = request.Hours,
            Note = note,
            CreatedAt = DateTime.UtcNow
        };

        await repo.AddTimeEntryAsync(entry);

        return entry.ToResponse();
    }

    public async Task<bool> UpdateTimeEntryAsync(Guid entryId, UpdateTimeEntryRequest request)
    {
        ValidateTimeInput(request.EmployeeId, request.Hours, request.Note);

        var details = await repo.GetTimeEntryDetailsAsync(entryId);

        if (details is null)
            return false;

        EnsureCanChangeTime(details, request.EmployeeId);
        await ChangeTimeAsync(details, request.WorkDate, request.Hours, request.Note);
        return true;
    }

    // Admin får ändra all tid, även på klarmarkerade uppdrag
    public async Task<bool> AdminUpdateTimeEntryAsync(Guid entryId, AdminUpdateTimeEntryRequest request)
    {
        var details = await repo.GetTimeEntryDetailsAsync(entryId);

        if (details is null)
            return false;

        EnsureBookingOpen(details);
        await ChangeTimeAsync(details, request.WorkDate, request.Hours, request.Note);
        return true;
    }

    public async Task<bool> AdminDeleteTimeEntryAsync(Guid entryId)
    {
        var details = await repo.GetTimeEntryDetailsAsync(entryId);

        if (details is null)
            return false;

        EnsureBookingOpen(details);
        await repo.DeleteTimeEntryAsync(details.Entry);
        return true;
    }

    private async Task ChangeTimeAsync(TimeEntryDetails details, DateOnly workDate, decimal hours, string? note)
    {
        var employeeId = details.Entry.EmployeeId;
        var trimmed = ValidateTimeInput(employeeId, hours, note);
        ValidateWorkDate(details.Booking, workDate);

        // Räkna bort postens egna timmar om den redan ligger på samma dag
        var reported = await repo.GetReportedHoursAsync(employeeId, workDate);
        if (details.Entry.WorkDate == workDate)
            reported -= details.Entry.Hours;

        if (reported + hours > BookingValidation.MaxHoursPerDay)
            throw new InvalidOperationException($"Den anställda har redan rapporterat {reported} timmar den dagen.");

        details.Entry.WorkDate = workDate;
        details.Entry.Hours = hours;
        details.Entry.Note = trimmed;

        await repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteTimeEntryAsync(Guid entryId, Guid employeeId)
    {
        var details = await repo.GetTimeEntryDetailsAsync(entryId);

        if (details is null)
            return false;

        EnsureCanChangeTime(details, employeeId);

        await repo.DeleteTimeEntryAsync(details.Entry);
        return true;
    }

    private static string? ValidateTimeInput(Guid employeeId, decimal hours, string? note)
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        if (hours <= 0 || hours > BookingValidation.MaxHoursPerDay)
            throw new ArgumentException($"Timmar måste vara mellan 0 och {BookingValidation.MaxHoursPerDay}.");

        var trimmed = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (trimmed?.Length > 500)
            throw new ArgumentException("Anteckningen får vara högst 500 tecken.");

        return trimmed;
    }

    private static void ValidateWorkDate(Booking booking, DateOnly workDate)
    {
        var firstDay = DateOnly.FromDateTime(booking.StartsAt);
        var lastDay = DateOnly.FromDateTime(booking.EndsAt);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (workDate < firstDay || workDate > lastDay)
            throw new ArgumentException("Datumet ligger utanför bokningens period.");

        if (workDate > today)
            throw new ArgumentException("Det går inte att rapportera tid i förväg.");
    }

    private static void EnsureCanChangeTime(TimeEntryDetails details, Guid employeeId)
    {
        if (details.Entry.EmployeeId != employeeId)
            throw new InvalidOperationException("Du kan bara ändra din egen tid.");

        EnsureBookingOpen(details);

        if (details.Service.FinishedAt is not null)
            throw new InvalidOperationException("Uppdraget är klarmarkerat. Ångra klarmarkeringen först.");
    }

    private static void EnsureBookingOpen(TimeEntryDetails details)
    {
        if (details.Booking.Status != BookingStatus.Booked)
            throw new InvalidOperationException("Tid kan bara ändras på bokade uppdrag.");
    }

    public async Task<IReadOnlyList<ServiceTimeResponse>?> GetReportedTimeAsync(Guid bookingId)
    {
        var details = await repo.GetBookingDetailsAsync(bookingId);

        if (details is null)
            return null;

        var entries = await repo.GetTimeEntriesForBookingAsync(bookingId);

        return details.Services
            .Select(line =>
            {
                var lineEntries = entries
                    .Where(t => t.BookingServiceId == line.Id)
                    .Select(t => t.ToResponse())
                    .ToList();

                return new ServiceTimeResponse(
                    line.ServiceId,
                    line.Name,
                    line.EmployeeId,
                    line.EstimatedHours,
                    lineEntries.Sum(t => t.Hours),
                    lineEntries);
            })
            .ToList();
    }

    public async Task<IReadOnlyList<EmployeeTimeEntryResponse>> GetTimeForEmployeeAsync(Guid employeeId, DateOnly from, DateOnly to)
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("En anställd måste anges.");

        if (to < from)
            throw new ArgumentException("Slutdatum kan inte vara före startdatum.");

        if (to.DayNumber - from.DayNumber > 62)
            throw new ArgumentException("Perioden får vara högst två månader.");

        return await repo.GetTimeEntriesForEmployeeAsync(employeeId, from, to);
    }

    public async Task<IReadOnlyList<HoursSummaryResponse>> GetHoursSummaryAsync(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ArgumentException("Slutdatum kan inte vara före startdatum.");

        return await repo.GetHoursSummaryAsync(from, to);
    }
}
