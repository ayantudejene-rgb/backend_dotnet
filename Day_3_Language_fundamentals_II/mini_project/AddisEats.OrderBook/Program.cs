using AddisEats.OrderBook;

var book = new OrderBook();

// Menu
var doroWat   = new MenuItem(7,  "Doro Wat",    "Main",     320m);
var tibs      = new MenuItem(8,  "Tibs",        "Main",     450m);
var shiro     = new MenuItem(9,  "Shiro",       "Main",     180m);
var injera    = new MenuItem(10, "Injera",      "Side",      30m);
var buna      = new MenuItem(11, "Buna",        "Beverage",  25m);
foreach (var m in new[] { doroWat, tibs, shiro, injera, buna })
    book.AddMenuItem(m);


var o1 = new Order("Almaz Bekele", "Bole");
o1.AddLine(doroWat, 2);
o1.AddLine(injera, 3);
book.PlaceOrder(o1);

var o2 = new Order("Dawit Tesfaye", "Bole");
o2.AddLine(tibs, 1);
o2.AddLine(buna, 2);
book.PlaceOrder(o2);

var o3 = new Order("Hanna Girma", "Kazanchis");
o3.AddLine(shiro, 4);
book.PlaceOrder(o3);


Console.WriteLine($"Bole orders (by total desc): {string.Join(", ", book.OrdersForArea("Bole").Select(o => $"{o.Customer}={o.Total:N2}"))}");
Console.WriteLine($"Total revenue:              {book.TotalRevenue:N2} ETB");
Console.WriteLine($"Busiest category:           {book.BusiestCategory()}");
Console.WriteLine($"Page 1 (5 per page):        {string.Join(", ", book.Page(1).Select(o => o.Customer))}");
Console.WriteLine($"Page 2 (5 per page):        {string.Join(", ", book.Page(2).Select(o => o.Customer))}");


var empty = new OrderBook();
Console.WriteLine($"Empty busiest category:     {empty.BusiestCategory()}");


try { o1.AddLine(doroWat, 0); }
catch (ArgumentException ex) { Console.WriteLine($"Rejected: {ex.Message}"); }
