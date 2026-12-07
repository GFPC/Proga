using System.Globalization;
using System.Text;
using Practice6.Banking;
using Practice6.Decorators;
using Practice6.Employees;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

IBankService sberbank = new Sberbank();
IBankService gazprombank = new Gazprombank();

Employee[] employees =
[
    new IntermediateEnglishSertificate(
        new Manager("Петров Иван Васильевич", 45000, gazprombank),
        "Экзамен по английскому",
        2007),
    new Engineer("Иванова Томара Евгеньевна", 60000, sberbank),
    new AcademicDegree(
        new Scientist("Сидоров Леонид Аркадьевич", 50000, gazprombank),
        "Влияние фазы луны на способность хомячков к полётам",
        2015,
        "Бесполезные исследования, требующие инвестиций правительства")
];

PrintEmployees(employees);

employees[2] = new IntermediateEnglishSertificate(
    employees[2],
    new DateOnly(2018, 6, 15),
    "Экзамен по английскому");
employees[1].BankService = gazprombank;

Console.WriteLine("============");
Console.WriteLine($"{employees[2].Name}: добавлен сертификат о владении английским языком");
Console.WriteLine($"{employees[1].Name}: банк изменён на {employees[1].BankService.Name}");
Console.WriteLine("============");
Console.WriteLine();

PrintEmployees(employees);

static void PrintEmployees(IEnumerable<Employee> employees)
{
    foreach (Employee employee in employees)
    {
        Console.WriteLine("================");
        Console.WriteLine(employee.Name);
        Console.WriteLine($"Базовая зарплата: {employee.BaseSalary:0.##}");
        Console.WriteLine($"Для перечисления зарплаты используется сервис {employee.BankService.Name}");
        Console.WriteLine($"Зарплата после удержания комиссии сервиса: {employee.CalculateSalary():0.##}");
        Console.WriteLine(employee.GetInfo());
        Console.WriteLine();
    }
}
