# Manual Test Cases

For each case, replace the five sample values at the top of `SalesCommission/Program.cs`, run `dotnet run --project SalesCommission/SalesCommission.csproj`, and compare the report with the expected results. Amounts are in EGP. Performance status uses these bands: Outstanding at 150% or more, Target Achieved from 100% to below 150%, Below Target from 75% to below 100%, and Needs Improvement below 75%.

## Valid cases (10)

| ID | Salary | Gross sales | Returns | Target | Expected result |
| --- | ---: | ---: | ---: | ---: | --- |
| V01 | 8,000 | 210,000 | 6,000 | 120,000 | Net 204,000; achievement 170%; Outstanding; rate 8%; commission 16,320; bonus 2,000; total 26,320 |
| V02 | 5,000 | 40,000 | 0 | 100,000 | Achievement 40%; Needs Improvement; rate 0%; commission 0; bonus 0; total 5,000 |
| V03 | 5,000 | 50,000 | 0 | 100,000 | Achievement 50%; Needs Improvement; rate 2%; commission 1,000; bonus 0; total 6,000 |
| V04 | 5,000 | 75,000 | 0 | 100,000 | Achievement 75%; Below Target; rate 2%; commission 1,500; bonus 0; total 6,500 |
| V05 | 5,000 | 100,000 | 0 | 100,000 | Achievement 100%; Target Achieved; rate 5%; commission 5,000; bonus 0; total 10,000 |
| V06 | 5,000 | 149,990 | 0 | 100,000 | Achievement 149.99%; Target Achieved; rate 5%; commission 7,499.50; bonus 0; total 12,499.50 |
| V07 | 5,000 | 150,000 | 7,500 | 95,000 | Achievement 150%; return rate 5%; Outstanding; rate 8%; commission 11,400; bonus 2,000; total 18,400 |
| V08 | 8,000 | 100,000 | 10,000 | 80,000 | Return rate 10%; achievement 112.50%; no deduction; commission 4,500; bonus 0; total 12,500 |
| V09 | 8,000 | 100,000 | 10,010 | 80,000 | Return rate 10.01%; deduction 2,249.75; final commission 2,249.75; bonus 0; total 10,249.75 |
| V10 | 8,000 | 0 | 0 | 100,000 | No division by zero; achievement 0%; return rate 0%; Needs Improvement; commission and bonus 0; total 8,000 |

## Invalid cases (6)

Each invalid case should print the expected error and skip the sales report.

| ID | Salary | Gross sales | Returns | Target | Expected error |
| --- | ---: | ---: | ---: | ---: | --- |
| I01 | -1 | 100,000 | 0 | 100,000 | `Error: Basic salary cannot be negative.` |
| I02 | 5,000 | -1 | 0 | 100,000 | `Error: Gross sales cannot be negative.` |
| I03 | 5,000 | 100,000 | -1 | 100,000 | `Error: Returned products value cannot be negative.` |
| I04 | 5,000 | 10,000 | 12,000 | 100,000 | `Error: Returned products value cannot exceed gross sales.` |
| I05 | 5,000 | 100,000 | 0 | 0 | `Error: Monthly target must be greater than zero.` |
| I06 | 5,000 | 100,000 | 0 | -100 | `Error: Monthly target must be greater than zero.` |
