using AddisEats.Ctalog;

var r = new Restaurant { Id = 14, Name = "Yod Abyssinia", Area = "Bole" };
Console.WriteLine(r.DisplayName);

var c1 = new Customer("Almaz Bekele", "0911223344");
var c2 = new Customer("Almaz Bekele", "0911223344");
Console.WriteLine($"record equal: {c1 == c2}");    

var k1 = new CustomerClass { Name = "Almaz", Phone = "0911" };
var k2 = new CustomerClass { Name = "Almaz", Phone = "0911" };
Console.WriteLine($"class equal:  {k1 == k2}");   

IDiscountPolicy[] policies = { new TenPercentOff(), new FiftyBirrOff(), new TwentyPercentOff() };
foreach (var p in policies)
    Console.WriteLine($"{p.GetType().Name}: {p.Apply(500m):N2}");

try { ValidateAmount(-1m); }
catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
finally { Console.WriteLine("finally ran."); }

static void ValidateAmount(decimal amount)
{
    if (amount <= 0m) throw new ArgumentException("Amount must be positive.");
}
