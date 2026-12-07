namespace Practice6.Banking;

public sealed class Sberbank : IBankService
{
    public string Name => "Сбербанк";

    public double CalculateSalary(double baseSalary) => baseSalary * 0.99;
}
