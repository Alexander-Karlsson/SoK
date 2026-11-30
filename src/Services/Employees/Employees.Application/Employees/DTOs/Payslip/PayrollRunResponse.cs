namespace Employees.Application.Employees.DTOs.Payslip;

public class PayrollRunResponse
{
    public int Created { get; set; }
    public List<string> AlreadyExists { get; set; } = new();
    public List<string> MissingPayroll { get; set; } = new();
}
