using Invoices.Application.Dtos;
using Invoices.Application.Helpers;
using Invoices.Application.Interfaces;
using Invoices.Domain.Entities;

namespace Invoices.Application.Services;

public class TemplateService(ITemplateRepository repo)
{
    public async Task<TemplateResponse> CreateTemplateAsync(CreateTemplateRequest request)
    {
        CheckDates(request);

        var template = new InvoiceTemplate { Id = Guid.NewGuid() };

        CopyFromRequest(template, request);

        var saved = await repo.AddAsync(template);
        return ToResponse(saved);
    }

    public async Task<TemplateResponse?> UpdateTemplateAsync(Guid id, CreateTemplateRequest request)
    {
        if (id == TemplateDefaults.StandardTemplateId &&
            (request.ActiveFrom != null || request.ActiveUntil != null))
        {
            throw new ArgumentException("Standardmallen kan inte ha datum");
        }

        CheckDates(request);

        var template = await repo.GetByIdAsync(id);

        if (template == null)
        {
            return null;
        }

        CopyFromRequest(template, request);

        await repo.UpdateAsync(template);
        return ToResponse(template);
    }

    public async Task<TemplateResponse?> ArchiveTemplateAsync(Guid id)
    {
        if (id == TemplateDefaults.StandardTemplateId)
        {
            throw new ArgumentException("Standardmallen kan inte arkiveras");
        }

        var template = await repo.GetByIdAsync(id);

        if (template == null)
        {
            return null;
        }

        var yesterday = DateOnly.FromDateTime(DateTime.Now).AddDays(-1);

        if (template.ActiveFrom != null && template.ActiveFrom > yesterday)
        {
            template.ActiveFrom = yesterday;
        }

        template.ActiveUntil = yesterday;

        await repo.UpdateAsync(template);
        return ToResponse(template);
    }

    public async Task<List<TemplateResponse>> GetAllAsync()
    {
        var templates = await repo.GetAllAsync();
        return templates.Select(ToResponse).ToList();
    }

    public async Task<TemplateResponse?> GetByIdAsync(Guid id)
    {
        var template = await repo.GetByIdAsync(id);
        return template == null ? null : ToResponse(template);
    }

    public async Task<List<TemplateResponse>> GetActiveAsync()
    {
        var templates = await repo.GetAllAsync();

        return templates
            .Select(ToResponse)
            .Where(t => t.Status == TemplateStatus.Active)
            .OrderByDescending(t => t.ActiveFrom != null || t.ActiveUntil != null)
            .ToList();
    }

    // Gör ett svar av den sparade mallen så att webben kan visa den
    public static TemplateResponse ToResponse(InvoiceTemplate template)
    {
        return new TemplateResponse
        {
            Id = template.Id,
            CompanyName = template.CompanyName,
            CompanyNumber = template.CompanyNumber,
            VatNumber = template.VatNumber,
            CompanyAddress = template.CompanyAddress,
            CompanyPostalCode = template.CompanyPostalCode,
            CompanyCity = template.CompanyCity,
            CompanyPhone = template.CompanyPhone,
            CompanyEmail = template.CompanyEmail,
            CompanyBankgiro = template.CompanyBankgiro,
            Logo = template.Logo,
            PrimaryColor = template.PrimaryColor,
            StandardText = template.StandardText,
            OurReference = template.OurReference,
            ActiveFrom = template.ActiveFrom,
            ActiveUntil = template.ActiveUntil,
            Status = CurrentStatus(template)
        };
    }

    // Tar det admin skrev i formuläret och lägger in det i mallen så det kan sparas
    private static void CopyFromRequest(InvoiceTemplate template, CreateTemplateRequest request)
    {
        template.CompanyName = request.CompanyName;
        template.CompanyNumber = request.CompanyNumber;
        template.VatNumber = request.VatNumber;
        template.CompanyAddress = request.CompanyAddress;
        template.CompanyPostalCode = request.CompanyPostalCode;
        template.CompanyCity = request.CompanyCity;
        template.CompanyPhone = request.CompanyPhone;
        template.CompanyEmail = request.CompanyEmail;
        template.CompanyBankgiro = request.CompanyBankgiro;
        template.Logo = request.Logo;
        template.PrimaryColor = request.PrimaryColor;
        template.StandardText = request.StandardText;
        template.OurReference = request.OurReference;
        template.ActiveFrom = request.ActiveFrom;
        template.ActiveUntil = request.ActiveUntil;
    }

    // Kollas bara om båda datumen är ifyllda
    private static void CheckDates(CreateTemplateRequest request)
    {
        if (request.ActiveFrom != null && request.ActiveUntil != null &&
            request.ActiveFrom > request.ActiveUntil)
        {
            throw new ArgumentException("Startdatum kan inte vara efter slutdatum");
        }
    }

    private static TemplateStatus CurrentStatus(InvoiceTemplate template)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        if (template.ActiveFrom != null && today < template.ActiveFrom)
        {
            return TemplateStatus.Upcoming;
        }

        if (template.ActiveUntil != null && today > template.ActiveUntil)
        {
            return TemplateStatus.Archived;
        }

        return TemplateStatus.Active;
    }
}