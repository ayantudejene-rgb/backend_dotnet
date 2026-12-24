namespace AddisEats.Api.Services;

public class CbeBirrProvider : IPaymentProvider
{
    public string Name => "CbeBirr";

    public bool Charge(string phone, decimal amountEtb)
    {
        if (amountEtb <= 0m) throw new ArgumentException("Amount must be positive.", nameof(amountEtb));
        return true;
    }
}