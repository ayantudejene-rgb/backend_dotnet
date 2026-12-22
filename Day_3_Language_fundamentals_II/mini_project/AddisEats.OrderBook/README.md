# AddisEats.OrderBook

Console application modelling a menu, orders, and reporting for Addis Eats.

## Run
    dotnet run

## Structure
- `MenuItem` — record (data): id, name, category, price in ETB
- `OrderLine` — record: pairs a MenuItem with a quantity
- `Order` — class (behaviour): lines, customer, area, computed Total
- `OrderBook` — class: menu, orders, and LINQ-based reporting

## Rules enforced
- Every money value is `decimal` with the `m` suffix — no `double` anywhere.
- Non-positive quantity or price throws `ArgumentException`.
- All querying is LINQ; no `foreach` is used for querying.
- Pagination orders by `PlacedOn` desc with a `Customer` tiebreaker,
  so page 2 never repeats a row from page 1.
- `BusiestCategory` returns `"None"` on an empty book instead of throwing.