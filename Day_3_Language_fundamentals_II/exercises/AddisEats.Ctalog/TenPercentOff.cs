namespace AddisEats.Ctalog;

public class TenPercentOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public class FiftyBirrOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}

public class TwentyPercentOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}