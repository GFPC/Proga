using Practice6.Banking;

namespace Practice6.Employees;

public abstract class Employee
{
    private readonly EmployeeData _data;

    protected Employee(string name, double baseSalary, IBankService bankService)
    {
        ArgumentNullException.ThrowIfNull(bankService);
        _data = new EmployeeData(name, baseSalary, bankService);
    }

    protected Employee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        // Все декораторы используют данные того же сотрудника.
        _data = employee._data;
    }

    public string Name
    {
        get => _data.Name;
        set => _data.Name = value;
    }

    public double BaseSalary
    {
        get => _data.BaseSalary;
        set => _data.BaseSalary = value;
    }

    public IBankService BankService
    {
        get => _data.BankService;
        set => _data.BankService = value ?? throw new ArgumentNullException(nameof(value));
    }

    public abstract string GetInfo();

    public double CalculateSalary() => BankService.CalculateSalary(BaseSalary);

    private sealed class EmployeeData(string name, double baseSalary, IBankService bankService)
    {
        public string Name { get; set; } = name;
        public double BaseSalary { get; set; } = baseSalary;
        public IBankService BankService { get; set; } = bankService;
    }
}
