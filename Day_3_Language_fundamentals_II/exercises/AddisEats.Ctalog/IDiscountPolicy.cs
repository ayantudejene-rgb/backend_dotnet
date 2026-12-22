namespace AddisEats.Ctalog;

public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}