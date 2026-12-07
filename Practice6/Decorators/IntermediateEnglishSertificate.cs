using System.Globalization;
using Practice6.Employees;

namespace Practice6.Decorators;

public sealed class IntermediateEnglishSertificate : EmployeeDecorator
{
    public IntermediateEnglishSertificate(
        Employee employee,
        string examinationTitle = "",
        int yearOfSertificate = 0) : base(employee)
    {
        ExaminationTitle = examinationTitle;
        YearOfSertificate = yearOfSertificate;
    }

    public IntermediateEnglishSertificate(Employee employee, DateOnly certificateDate, string examinationTitle = "")
        : this(employee, examinationTitle, certificateDate.Year)
    {
        CertificateDate = certificateDate;
    }

    public string ExaminationTitle { get; }
    public int YearOfSertificate { get; }
    public DateOnly? CertificateDate { get; }

    public override string GetInfo()
    {
        var lines = new List<string> { "Английский язык: Intermediate" };

        if (!string.IsNullOrWhiteSpace(ExaminationTitle))
            lines.Add($"Экзамен: {ExaminationTitle}");

        if (CertificateDate is DateOnly date)
            lines.Add($"Дата получения сертификата: {date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}");
        else if (YearOfSertificate > 0)
            lines.Add($"Год получения сертификата: {YearOfSertificate}");

        return AppendInfo(lines);
    }
}
