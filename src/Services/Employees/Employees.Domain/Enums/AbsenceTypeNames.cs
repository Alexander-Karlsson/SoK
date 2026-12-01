namespace Employees.Domain.Enums;

public static class AbsenceTypeNames
{
    public static string TranslateToSwedish(this AbsenceType type) => type switch
    {
        AbsenceType.Sick => "Sjuk",
        AbsenceType.Vacation => "Semester",
        AbsenceType.UnpaidLeave => "Tjänstledig",
        AbsenceType.Childcare => "VAB",
        _ => "Övrigt"
    };
}