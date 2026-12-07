namespace Practice6.Banking;

public interface IBankService
{
    string Name { get; }
    double CalculateSalary(double baseSalary);
}
