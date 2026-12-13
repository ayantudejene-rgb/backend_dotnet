using System.Globalization;

var topUps = new List<(string Customer, string Network, decimal Amount)>();

while (topUps.Count < 5)
{
    Console.Write($"Customer {topUps.Count + 1} name: ");
    string? name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty. Try again.");
        continue;
    }

    Console.Write("Network (Ethio Telecom / Safaricom): ");
    string? network = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(network))
    {
        Console.WriteLine("Network cannot be empty. Try again.");
        continue;
    }

    Console.Write("Amount in ETB: ");
    string? entry = Console.ReadLine();

    if (!decimal.TryParse(entry, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
    {
        Console.WriteLine("That is not a number. Try again.");
        continue;
    }
    if (amount <= 0m)
    {
        Console.WriteLine("Amount must be greater than zero. Try again.");
        continue;
    }
    if (amount > 5000m)
    {
        Console.WriteLine("Amount cannot exceed 5,000 ETB. Try again.");
        continue;
    }

    topUps.Add((name.Trim(), network.Trim(), amount));
}

Console.WriteLine();
Console.WriteLine($"{"Customer",-14}{"Network",-15}{"Amount",10}{"Bonus",9}{"Credited",11}");
Console.WriteLine(new string('-', 59));

decimal grandTotal = 0m;

foreach (var (customer, network, amount) in topUps)
{
    // Switch expression for the bonus rate.
    decimal rate = network switch
    {
        "Ethio Telecom" => 0.05m,
        "Safaricom"     => 0.03m,
        _               => 0m
    };

    decimal bonus = amount * rate;

    // Extra 20 ETB for top-ups of 1,000 ETB or more.
    decimal extra = amount >= 1000m ? 20m : 0m;

    decimal credited = amount + bonus + extra;
    grandTotal += credited;

    Console.WriteLine($"{customer,-14}{network,-15}{amount,10:N2}{bonus,9:N2}{credited,11:N2}");
}

Console.WriteLine(new string('-', 59));
Console.WriteLine($"{"Grand total",-29}{grandTotal,30:N2} ETB");
