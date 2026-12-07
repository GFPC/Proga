namespace Practice6.Banking;

public sealed class Gazprombank : IBankService
{
    public string Name => "Газпромбанк";

    public double CalculateSalary(double baseSalary) => baseSalary * 0.985;
}
