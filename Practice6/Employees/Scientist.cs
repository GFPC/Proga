using Practice6.Banking;

namespace Practice6.Employees;

public sealed class Scientist(string name, double baseSalary, IBankService bankService)
    : Employee(name, baseSalary, bankService)
{
    public override string GetInfo() => "Должность: Научный сотрудник";
}
