namespace Employees.Application.Employees.Services;

public enum PayslipResult
{
    Ok,
    EmployeeNotFound,
    PayrollNotFound,
    AlreadyExists,
    PayslipNotFound,
    NotEmployed,
    TooEarlyToGeneratePayslip
}