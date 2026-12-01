using Employees.Application.Employees.DTOs.Payslip;
using Employees.Application.Employees.Services;
using Microsoft.AspNetCore.Mvc;

namespace Employees.Api.Controllers;

[ApiController]
[Route("api/payroll-runs")]
public class PayrollRunsController(PayslipService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Run([FromBody] CreatePayslipRequest request)
    {
        var result = await service.RunPayrollAsync(request.Year, request.Month);
        return Ok(result);
    }
}
