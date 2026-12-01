using Invoices.Application.Dtos;
using Invoices.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Invoices.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TemplatesController(TemplateService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTemplateRequest request)
    {
        try
        {
            var template = await service.CreateTemplateAsync(request);
            return Ok(template);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("{id:guid}")]
    public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] CreateTemplateRequest request)
    {
        try
        {
            var template = await service.UpdateTemplateAsync(id, request);

            if (template == null)
            {
                return NotFound();
            }

            return Ok(template);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("{id:guid}/archive")]
    public async Task<IActionResult> ArchiveTemplate(Guid id)
    {
        try
        {
            var template = await service.ArchiveTemplateAsync(id);

            if (template == null)
            {
                return NotFound();
            }

            return Ok(template);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetActive()
    {
        var templates = await service.GetActiveAsync();
        return Ok(templates);
    }

    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetAll()
    {
        var templates = await service.GetAllAsync();
        return Ok(templates);
    }

    [HttpGet]
    [Route("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var template = await service.GetByIdAsync(id);
        if (template == null)
        {
            return NotFound();
        }
        return Ok(template);
    }
}
