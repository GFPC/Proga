using Practice6.Employees;

namespace Practice6.Decorators;

public sealed class AcademicDegree(
    Employee employee,
    string dissertationTitle = "",
    int year = 0,
    string scienceArea = "") : EmployeeDecorator(employee)
{
    public string DissertationTitle { get; } = dissertationTitle;
    public int Year { get; } = year;
    public string ScienceArea { get; } = scienceArea;

    public override string GetInfo()
    {
        var lines = new List<string> { "Учёная степень" };

        if (!string.IsNullOrWhiteSpace(DissertationTitle))
            lines.Add($"Научная работа: {DissertationTitle}");

        if (Year > 0)
            lines.Add($"Год защиты: {Year}");

        if (!string.IsNullOrWhiteSpace(ScienceArea))
            lines.Add($"Область: {ScienceArea}");

        return AppendInfo(lines);
    }
}
