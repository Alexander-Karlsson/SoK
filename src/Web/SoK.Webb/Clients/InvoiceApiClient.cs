using Invoices.Application.Dtos;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoK.Webb.Clients;

public class InvoiceApiClient(HttpClient httpClient)
{
    // Status kommer som text istället för siffra, tex Draft
    private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // Hämtar alla fakturor, ger en tom lista om det är tomt
    public async Task<List<InvoiceResponse>> GetAllAsync()
    {
        var invoices = await httpClient.GetFromJsonAsync<List<InvoiceResponse>>("api/invoices", jsonOptions);

        return invoices ?? new();
    }

    // Hämtar bara en kunds fakturor, ger en tom lista om kunden inte har några
    public async Task<List<InvoiceResponse>> GetByCustomerAsync(Guid customerId)
    {
        var invoices = await httpClient.GetFromJsonAsync<List<InvoiceResponse>>($"api/invoices/customer/{customerId}", jsonOptions);

        return invoices ?? new();
    }

    // Hämtar en faktura med rader, kund och mall, ger null om den inte finns
    public async Task<InvoiceResponse?> GetByIdAsync(Guid id)
    {
        var response = await httpClient.GetAsync($"api/invoices/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InvoiceResponse>(jsonOptions);
    }

    // Hämtar alla fakturamallar, ger null om det gick bra annars felmeddelande
    public async Task<List<TemplateResponse>> GetTemplatesAsync()
    {
        var templates = await httpClient.GetFromJsonAsync<List<TemplateResponse>>("api/templates", jsonOptions);

        return templates ?? new();
    }

    // Hämtar alla mallar, även kommande och arkiverade
    public async Task<List<TemplateResponse>> GetAllTemplatesAsync()
    {
        var templates = await httpClient.GetFromJsonAsync<List<TemplateResponse>>("api/templates/all", jsonOptions);

        return templates ?? new();
    }

    // Hämtar en mall, ger null om den inte finns
    public async Task<TemplateResponse?> GetTemplateByIdAsync(Guid id)
    {
        var response = await httpClient.GetAsync($"api/templates/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TemplateResponse>(jsonOptions);
    }

    // Skapar en ny mall, ger null om det gick bra annars felmeddelande
    public async Task<string?> CreateTemplateAsync(CreateTemplateRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/templates", request);

        return await ErrorMessage(response, "Det gick inte att spara mallen");
    }

    // Ändrar en mall, ger null om det gick bra annars felmeddelande
    public async Task<string?> UpdateTemplateAsync(Guid id, CreateTemplateRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/templates/{id}", request);

        return await ErrorMessage(response, "Det gick inte att spara ändringarna");
    }

    // Arkiverar en mall, ger null om det gick bra annars ett felmeddelande
    public async Task<string?> ArchiveTemplateAsync(Guid id)
    {
        var response = await httpClient.PutAsync($"api/templates/{id}/archive", null);

        return await ErrorMessage(response, "Det gick inte att arkivera mallen.");
    }

    // Ändrar status på en faktura tex Sent eller Paid, ger true om det gick bra
    public async Task<bool> UpdateStatusAsync(Guid id, string status)
    {
        var response = await httpClient.PutAsJsonAsync($"api/invoices/{id}/status", new { status });

        return response.IsSuccessStatusCode;
    }

    // Tittar på svaret från API:t och tar fram ett felmeddelande att visa
    // - Gick det bra: null
    // - API:t sa nej (400): visa API:ts egen text, tex "Startdatum kan inte vara efter slutdatum"
    // - Mallen fanns inte (404): visa att mallen inte finns
    // - Något annat gick fel: visa texten vi skickade in, tex "Det gick inte att spara mallen."
    private static async Task<string?> ErrorMessage(HttpResponseMessage response, string fallback)
    {
        if (response.IsSuccessStatusCode)
        {
            return null;
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return await response.Content.ReadAsStringAsync();
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return "Mallen finns inte längre";
        }

        return fallback;
    }
}
