namespace Employees.Application.Employees.DTOs.Absence;

public class VacationSummaryResponse
{
    public int Year { get; set; }
    public int Total { get; set; }
    public int Used { get; set; }
    public int Remaining { get; set; }
}
