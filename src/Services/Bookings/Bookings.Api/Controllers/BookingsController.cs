using Bookings.Application.Bookings.DTOs.Request;
using Bookings.Application.Bookings.Mappings;
using Bookings.Application.Bookings.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookings.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(BookingAppService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        try
        {
            var details = await service.CreateBookingAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = details.Booking.Id }, details.ToResponse());
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var details = await service.GetByIdAsync(id);

        if (details is null)
            return NotFound();

        return Ok(details.ToResponse());
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid? customerId)
    {
        var bookings = await service.GetAllAsync(customerId);
        return Ok(bookings.Select(b => b.ToSummary()));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookingRequest request)
    {
        try
        {
            return await service.UpdateBookingAsync(id, request)
                ? NoContent()
                : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        try
        {
            return await service.CancelBookingAsync(id)
                ? NoContent()
                : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            return await service.DeleteBookingAsync(id) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteBookingRequest request)
    {
        try
        {
            return await service.CompleteBookingAsync(id, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, "Kunde inte nå Invoices.");
        }
    }

    [HttpPost("{id:guid}/services/{serviceId:guid}/take")]
    public async Task<IActionResult> TakeService(Guid id, Guid serviceId, [FromBody] TakeServiceRequest request)
    {
        try
        {
            return await service.TakeServiceAsync(id, serviceId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/services/{serviceId:guid}/release")]
    public async Task<IActionResult> ReleaseService(Guid id, Guid serviceId, [FromBody] ReleaseServiceRequest request)
    {
        try
        {
            return await service.ReleaseServiceAsync(id, serviceId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("open")]
    public async Task<IActionResult> GetOpenAssignments([FromQuery] string? title)
    => Ok(await service.GetOpenAssignmentsAsync(title));

    [HttpGet("assignments")]
    public async Task<IActionResult> GetAssignments([FromQuery] Guid employeeId)
    {
        try
        {
            return Ok(await service.GetAssignmentsForEmployeeAsync(employeeId));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:guid}/services/{serviceId:guid}/time")]
    public async Task<IActionResult> ReportTime(Guid id, Guid serviceId, [FromBody] ReportTimeRequest request)
    {
        try
        {
            var entry = await service.ReportTimeAsync(id, serviceId, request);
            return entry is not null ? Ok(entry) : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{id:guid}/time")]
    public async Task<IActionResult> GetReportedTime(Guid id)
    {
        var time = await service.GetReportedTimeAsync(id);
        return time is not null ? Ok(time) : NotFound();
    }

    [HttpPut("time/{entryId:guid}")]
    public async Task<IActionResult> UpdateTime(Guid entryId, [FromBody] UpdateTimeEntryRequest request)
    {
        try
        {
            return await service.UpdateTimeEntryAsync(entryId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("time/{entryId:guid}")]
    public async Task<IActionResult> DeleteTime(Guid entryId, [FromQuery] Guid employeeId)
    {
        try
        {
            return await service.DeleteTimeEntryAsync(entryId, employeeId) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("admin/time/{entryId:guid}")]
    public async Task<IActionResult> AdminUpdateTime(Guid entryId, [FromBody] AdminUpdateTimeEntryRequest request)
    {
        try
        {
            return await service.AdminUpdateTimeEntryAsync(entryId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("admin/time/{entryId:guid}")]
    public async Task<IActionResult> AdminDeleteTime(Guid entryId)
    {
        try
        {
            return await service.AdminDeleteTimeEntryAsync(entryId) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:guid}/services/{serviceId:guid}")]
    public async Task<IActionResult> RemoveService(Guid id, Guid serviceId)
    {
        try
        {
            return await service.RemoveServiceAsync(id, serviceId) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/services/{serviceId:guid}/finish")]
    public async Task<IActionResult> FinishService(Guid id, Guid serviceId, [FromBody] FinishServiceRequest request)
    {
        try
        {
            return await service.FinishServiceAsync(id, serviceId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/services/{serviceId:guid}/reopen")]
    public async Task<IActionResult> ReopenService(Guid id, Guid serviceId, [FromBody] ReopenServiceRequest request)
    {
        try
        {
            return await service.ReopenServiceAsync(id, serviceId, request) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("time")]
    public async Task<IActionResult> GetTimeForEmployee(
    [FromQuery] Guid employeeId, [FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        try
        {
            return Ok(await service.GetTimeForEmployeeAsync(employeeId, from, to));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("time/summary")]
    public async Task<IActionResult> GetHoursSummary([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        try
        {
            return Ok(await service.GetHoursSummaryAsync(from, to));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
