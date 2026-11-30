namespace Employees.Domain.Enums;

public static class EmployeeTypeNames
{
    public static string TranslateToSwedish(this EmployeeType type) => type switch
    {
        EmployeeType.Permanent => "Tillsvidareanställd",
        EmployeeType.Temporary => "Visstidsanställd",
        EmployeeType.Hourly => "Timanställd",
        EmployeeType.Intern => "Praktikant",
        _ => "Övrigt"
    };
}