# AddisEats.TopUp

Console app that processes five TeleBirr top-ups in one run.

## Run
    dotnet run

## Rules
- Amount must be a number, greater than 0, and at most 5,000 ETB.
- Bonus: 5% Ethio Telecom, 3% Safaricom, 0% otherwise (switch expression).
- Extra 20 ETB on any top-up of 1,000 ETB or more.
- All money is `decimal` with the `m` suffix; no `double` appears anywhere.