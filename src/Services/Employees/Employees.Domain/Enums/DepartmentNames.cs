namespace Employees.Domain.Enums;

public static class DepartmentNames
{
    public static string TranslateToSwedish(this Department department) => department switch
    {
        Department.Operations => "Drift",
        Department.Logistics => "Logistik",
        Department.CustomerService => "Kundtjänst",
        Department.Sales => "Försäljning",
        Department.Finance => "Ekonomi",
        Department.Marketing => "Marknadsföring",
        Department.HumanResources => "HR",
        Department.IT => "IT",
        _ => "Övrigt"
    };
}