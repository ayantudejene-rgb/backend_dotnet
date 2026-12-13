// EXERCISE 2:

using System.Globalization;

Console.WriteLine("Ayantu Dejene");
Console.WriteLine(DateTime.Now.ToString("dd MMM yyyy", CultureInfo.InvariantCulture));
Console.WriteLine("CodeOps Module 4 — .NET track");

// EXERCISE 3:
using System.Globalization;

int quantity = 2;
long orderTimestamp = 1765584000000L;
decimal orderTotal = 480.50m;
double distanceKm = 4.7;
bool isOpen = true;
char areaCode = 'B';
string restaurant = "Yod Abyssinia";
DateTime openedAt = new DateTime(2026, 12, 13, 19, 30, 0);

Console.WriteLine($"quantity:      {quantity}      ({quantity.GetType().Name})");
Console.WriteLine($"orderTimestamp:{orderTimestamp} ({orderTimestamp.GetType().Name})");
Console.WriteLine($"orderTotal:    {orderTotal:N2}    ({orderTotal.GetType().Name})");
Console.WriteLine($"distanceKm:    {distanceKm}      ({distanceKm.GetType().Name})");
Console.WriteLine($"isOpen:        {isOpen}         ({isOpen.GetType().Name})");
Console.WriteLine($"areaCode:      {areaCode}         ({areaCode.GetType().Name})");
Console.WriteLine($"restaurant:    {restaurant} ({restaurant.GetType().Name})");
Console.WriteLine($"openedAt:      {openedAt:dd MMM yyyy HH:mm} ({openedAt.GetType().Name})");

//EXERCISE 4:
decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine($"{"Subtotal",-10}{subtotal,10:N2} ETB");
Console.WriteLine($"{"Delivery",-10}{deliveryFee,10:N2} ETB");
Console.WriteLine($"{"Total",-10}{total,10:N2} ETB");

//EXERCISE 5:
int intResult = 7 / 2;
Console.WriteLine($"7 / 2 as int:     {intResult}");       

decimal decimalResult = (decimal)7 / 2;
Console.WriteLine($"7 / 2 as decimal: {decimalResult}");    

// EXERCISE 6:
int a = 120;
int b = a;   
b = 140;     
Console.WriteLine($"a = {a}, b = {b}");        

var list1 = new List<string> { "Bole" };
var list2 = list1;    
list2.Add("Piassa");  
Console.WriteLine($"list1.Count = {list1.Count}, list2.Count = {list2.Count}"); 

//EXERCISE 7:
string? note = null;

// 1. Explicit null check
if (note != null)
    Console.WriteLine($"check:   length {note.Length}");
else
    Console.WriteLine("check:   no note");

// 2. Null-coalescing fallback
string safe = note ?? "";
Console.WriteLine($"??:      length {safe.Length}");

// 3. Null-conditional
int? length = note?.Length;
Console.WriteLine($"?.:      length {length ?? 0}");

//EXERCISE 8:
Console.Write("Enter an ETB amount: ");
string? entry = Console.ReadLine();

if (!decimal.TryParse(entry, out decimal amount))
{
    Console.WriteLine("That is not a number.");
}
else if (amount <= 0m)
{
    Console.WriteLine("Amount must be greater than zero.");
}
else
{
    Console.WriteLine($"Received {amount:N2} ETB");
}