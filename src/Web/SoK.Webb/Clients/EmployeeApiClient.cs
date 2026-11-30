using Employees.Application.Employees.DTOs;
using Employees.Application.Employees.DTOs.Employee;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoK.Webb.Clients;

public class EmployeeApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<List<EmployeeResponse>> GetAllAsync()
        => await httpClient.GetFromJsonAsync<List<EmployeeResponse>>("api/employees", jsonOptions) ?? new();

    public async Task<EmployeeResponse?> GetByIdAsync(Guid id)
    {
        var response = await httpClient.GetAsync($"api/employees/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<EmployeeResponse>(jsonOptions);
    }

    public async Task<(EmployeeResponse? Employee, string? Error)> CreateAsync(CreateEmployeeRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/employees", request, jsonOptions);

        if (response.IsSuccessStatusCode)
        {
            var employee = await response.Content.ReadFromJsonAsync<EmployeeResponse>(jsonOptions);
            return (employee, null);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(jsonOptions);
            return (null, error?.Message);
        }

        return (null, "Kunde inte spara den anställda.");
    }

    public async Task<(EmployeeResponse? Employee, string? Error)> UpdateAsync(Guid id, UpdateEmployeeRequest request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/employees/{id}", request, jsonOptions);
        if (response.IsSuccessStatusCode)
        {
            var employee = await response.Content.ReadFromJsonAsync<EmployeeResponse>(jsonOptions);
            return (employee, null);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(jsonOptions);
            return (null, error?.Message);
        }

        return (null, "Kunde inte uppdatera den anställda.");
    }

    public async Task<EmployeeResponse?> DeactivateAsync(Guid id, DateOnly endDate)
    {
        var request = new DeactivateEmployeeRequest { EmploymentEndDate = endDate };
        var response = await httpClient.PutAsJsonAsync($"api/employees/{id}/deactivate", request, jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<EmployeeResponse>(jsonOptions);
    }

    public async Task<EmployeeResponse?> ReactivateAsync(Guid id, DateOnly startDate)
    {
        var request = new ReactivateEmployeeRequest { EmploymentStartDate = startDate };
        var response = await httpClient.PutAsJsonAsync($"api/employees/{id}/reactivate", request, jsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<EmployeeResponse>(jsonOptions);
    }
}