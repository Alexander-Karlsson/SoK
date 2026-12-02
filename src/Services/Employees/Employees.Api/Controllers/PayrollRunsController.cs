using Employees.Application.Employees.DTOs;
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
        if (PayslipService.IsTooEarly(request.Year, request.Month))
            return BadRequest(new ErrorResponse("Lönen för månaden kan köras först från den 20:e."));

        var result = await service.RunPayrollAsync(request.Year, request.Month);
        return Ok(result);
    }
}
