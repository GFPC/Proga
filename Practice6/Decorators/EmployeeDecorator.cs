using Practice6.Employees;

namespace Practice6.Decorators;

public abstract class EmployeeDecorator(Employee employee) : Employee(employee)
{
    public Employee Employee { get; } = employee;

    public override string GetInfo() => Employee.GetInfo();

    protected string AppendInfo(IEnumerable<string> lines)
    {
        return string.Join(Environment.NewLine, [Employee.GetInfo(), "------------", .. lines]);
    }
}
