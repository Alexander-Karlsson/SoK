using SoK.Webb.Services.Customers.DTOs;
using SoK.Webb.Services.Customers.Enums;

namespace SoK.Webb.Services.Customers;

public static class CustomerDisplayExtensions
{
    public static string DisplayName(this CustomerResponseDto customer)
    {
        var name = customer.CustomerType == CustomerType.Company
            ? customer.CompanyName
            : $"{customer.FirstName} {customer.LastName}".Trim();

        return string.IsNullOrWhiteSpace(name) ? customer.CustomerNumber : name;
    }
}
