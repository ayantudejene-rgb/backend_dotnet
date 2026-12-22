// EXERCISE 1
public static decimal DeliveryFee(string area, bool isVip = false)
{
    if (isVip) return 0m;
    return area switch
    {
        "Bole"      => 50m,
        "Piassa"    => 65m,
        "Kazanchis" => 60m,
        _           => 80m
    };
}


Console.WriteLine(DeliveryFee("Bole"));                          

Console.WriteLine(DeliveryFee("Bole", isVip: true));             

Console.WriteLine(DeliveryFee("Piassa"));                        

Console.WriteLine("------------------------------------");



// EXERCISE 2
public static void Describe(int value)     => Console.WriteLine($"int: {value}");
public static void Describe(string value)  => Console.WriteLine($"string: {value}");
public static void Describe(decimal value) => Console.WriteLine($"decimal: {value:N2}");

Describe(42);              
Describe("Almaz");         
Describe(480.50m);         

// Fourth overload that differs ONLY by return type — does NOT compile:
// public static string Describe(int value) => "hello";
//
// Compiler error:
//   CS0111: Type 'Program' already defines a member called 'Describe'
//           with the same parameter types.
//
// Why: a method signature is name + parameter types. Return type is NOT part
// of the signature, so the compiler cannot choose between them at a call site.
Console.WriteLine("------------------------------------");

// EXERCISE 3
public class Restaurant
{
    public int Id { get; init; }           
    public string Name { get; set; } = ""; 
    public string Area { get; set; } = ""; 

    public string DisplayName => $"{Name} ({Area})"; 
}
var r = new Restaurant { Id = 14, Name = "Yod Abyssinia", Area = "Bole" };
Console.WriteLine(r.DisplayName);   

r.Name = "Yod Abyssinia — Bole";    
Console.WriteLine(r.DisplayName);   

// r.Id =  compile error: init-only property cannot be reassigned
Console.WriteLine("------------------------------------");


// EXERCISE 4
public record Customer(string Name, string Phone);

var a = new Customer("Almaz Bekele", "0911223344");
var b = new Customer("Almaz Bekele", "0911223344");
Console.WriteLine(a == b);          

// Same data as a CLASS:
public class CustomerClass
{
    public string Name  { get; init; } = "";
    public string Phone { get; init; } = "";
}

var c = new CustomerClass { Name = "Almaz Bekele", Phone = "0911223344" };
var d = new CustomerClass { Name = "Almaz Bekele", Phone = "0911223344" };
Console.WriteLine(c == d);          
Console.WriteLine("------------------------------------");

// EXERCISE 5
public class Order
{
    public int Id { get; init; }
    public string CustomerName { get; init; } = "";
    public string Area { get; init; } = "";
    public decimal Subtotal { get; init; }
    public DateTime PlacedOn { get; init; }
}
List<Order> orders = GetOrders(); 

var boleOver500 = orders
    .Where(o => o.Area == "Bole" && o.Subtotal > 500m)
    .ToList();

var sortedNames = orders
    .Select(o => o.CustomerName)
    .OrderBy(n => n)
    .ToList();

var kazanchisRevenue = orders
    .Where(o => o.Area == "Kazanchis")
    .Sum(o => o.Subtotal);

var page3 = orders
    .OrderByDescending(o => o.PlacedOn)
    .Skip(20)
    .Take(10)
    .ToList();
Console.WriteLine("------------------------------------");


// EXERCISE 6
public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

public class TenPercentOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public class FiftyBirrOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}


public static decimal CalculateTotal(decimal amount, IDiscountPolicy policy)
    => policy.Apply(amount);


public class TwentyPercentOff : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}

// Demo
Console.WriteLine(CalculateTotal(500m, new TenPercentOff()));    
Console.WriteLine(CalculateTotal(500m, new FiftyBirrOff()));     
Console.WriteLine(CalculateTotal(500m, new TwentyPercentOff())); 
Console.WriteLine("------------------------------------");

// EXERCISE 7
public static void ValidateAmount(decimal amount)
{
    if (amount <= 0m) throw new ArgumentException("Amount must be positive.");
    Console.WriteLine($"Accepted: {amount:N2} ETB");
}

// 1. No throw
try
{
    ValidateAmount(100m);
}
catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
finally { Console.WriteLine("finally ran (valid case)."); }

// 2. Throw
try
{
    ValidateAmount(-5m);
    Console.WriteLine("This line never prints.");
}
catch (ArgumentException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
finally { Console.WriteLine("finally ran (invalid case)."); }
Console.WriteLine("------------------------------------");


