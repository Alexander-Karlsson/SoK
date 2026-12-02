using Bookings.Application.Bookings.DTOs.Request;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using SoK.Webb.Clients;
using System.Globalization;

namespace SoK.Webb.Components.Pages.EmployeePages;

public partial class MyTime
{
    [CascadingParameter]
    private Task<AuthenticationState> AuthState { get; set; } = default!;

    private static readonly CultureInfo Sv = new("sv-SE");
    private static readonly string[] DayNames = ["Mån", "Tis", "Ons", "Tor", "Fre", "Lör", "Sön"];

    private Guid? employeeId;
    private bool loading = true;
    private bool busy;
    private string? error;

    private DateOnly weekStart = MondayOf(Today);
    private List<EmployeeTimeEntryResponse> entries = [];
    private List<TimeRow> rows = [];

    private Guid? editingId;
    private Guid? confirmDeleteId;
    private DateOnly editDate;
    private decimal editHours;
    private string? editNote;

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    private DateOnly WeekEnd => weekStart.AddDays(6);
    private IEnumerable<DateOnly> Days => Enumerable.Range(0, 7).Select(weekStart.AddDays);
    private int WeekNumber => ISOWeek.GetWeekOfYear(weekStart.ToDateTime(TimeOnly.MinValue));

    private static string DayName(DateOnly day) => DayNames[((int)day.DayOfWeek + 6) % 7];
    private string DayClass(DateOnly day) => day == Today ? "time-today" : "";
    private decimal DayTotal(DateOnly day) => entries.Where(e => e.WorkDate == day).Sum(e => e.Hours);
    private decimal WeekTotal => entries.Sum(e => e.Hours);

    protected override async Task OnInitializedAsync()
    {
        var state = await AuthState;
        var user = await UserManager.GetUserAsync(state.User);
        employeeId = user?.EmployeeId;

        if (employeeId is not null)
            await LoadAsync();

        loading = false;
    }

    private async Task LoadAsync()
    {
        busy = true;
        error = null;

        try
        {
            entries = await AssignmentApiClient.GetTimeForEmployeeAsync(employeeId!.Value, weekStart, WeekEnd);

            // En rad per uppdrag: samma tjänst i olika bokningar blir olika rader
            rows = entries
                .GroupBy(e => (e.BookingId, e.ServiceId))
                .Select(g => new TimeRow(g.First().ServiceName, g.First().BookingStartsAt, g.ToList()))
                .OrderBy(r => r.ServiceName)
                .ThenBy(r => r.BookingStartsAt)
                .ToList();
        }
        catch (HttpRequestException)
        {
            entries = [];
            rows = [];
            error = "Kunde inte hämta tidsregistreringen. Försök igen senare.";
        }

        busy = false;
    }

    private async Task ChangeWeekAsync(int weeks)
    {
        weekStart = weekStart.AddDays(7 * weeks);
        await LoadAsync();
    }

    private async Task ThisWeekAsync()
    {
        weekStart = MondayOf(Today);
        await LoadAsync();
    }

    private void StartEdit(EmployeeTimeEntryResponse e)
    {
        editingId = e.Id;
        confirmDeleteId = null;
        editDate = e.WorkDate;
        editHours = e.Hours;
        editNote = e.Note;
        error = null;
    }

    private void CancelEdit() => editingId = null;

    private async Task SaveEditAsync()
    {
        busy = true;
        var result = await AssignmentApiClient.UpdateTimeAsync(editingId!.Value, new UpdateTimeEntryRequest
        {
            EmployeeId = employeeId!.Value,
            WorkDate = editDate,
            Hours = editHours,
            Note = editNote
        });

        if (result is null)
        {
            editingId = null;
            await LoadAsync();
        }
        else
        {
            error = result;
            busy = false;
        }
    }

    private async Task DeleteAsync(Guid entryId)
    {
        busy = true;
        var result = await AssignmentApiClient.DeleteTimeAsync(entryId, employeeId!.Value);
        confirmDeleteId = null;

        await LoadAsync();
        error = result;
    }

    private static DateOnly MondayOf(DateOnly date)
        => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    private sealed record TimeRow(string ServiceName, DateTime BookingStartsAt, List<EmployeeTimeEntryResponse> Entries)
    {
        public decimal Total => Entries.Sum(e => e.Hours);

        public decimal HoursOn(DateOnly day) => Entries.Where(e => e.WorkDate == day).Sum(e => e.Hours);

        public string NotesOn(DateOnly day) => string.Join(Environment.NewLine, Entries
            .Where(e => e.WorkDate == day && !string.IsNullOrWhiteSpace(e.Note))
            .Select(e => e.Note));
    }
}