# Sales Commission Console App

A .NET 10 console program that calculates an employee's net sales, target achievement, commission, return penalty, performance bonus, and final monthly compensation. It also validates the input values and handles zero gross sales without dividing by zero.

## Run

```powershell
dotnet run --project SalesCommission/SalesCommission.csproj
```

The sample employee data is defined at the top of `SalesCommission/Program.cs`. Change those five values to try another scenario.

## Calculation rules

- Net sales = gross sales - returned products.
- Target achievement = net sales / monthly target * 100.
- Commission rate: 0% below 50% achievement, 2% from 50% to below 100%, 5% from 100% to below 150%, and 8% at 150% or above.
- If returned products exceed 10% of gross sales, half of the original commission is deducted.
- The EGP 2,000 performance bonus applies at 150% achievement or above when the return rate is 5% or less.
- Final compensation = basic salary + final commission + performance bonus.

## Test cases

`test-cases.md` contains 10 valid and 6 invalid manual cases, including commission boundaries, return penalties, the bonus rule, and zero sales. For each case, replace the sample data in `Program.cs` and run the command above.

## Git workflow

The assignment work is on `assignment/1-16`. Feature branches were used to practice merges, rebase, cherry-pick, revert, restore, reset, and reflog recovery.
