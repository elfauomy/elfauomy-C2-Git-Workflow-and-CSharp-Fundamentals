# Manual Test Cases

For each valid case, set `basicSalary`, `grossSales`, `returnedProducts`, and `monthlyTarget` at the top of `SalesCommission/Program.cs`, run the program, and compare the calculated values. Amounts are in EGP.

## Valid cases (10)

| ID | Salary | Gross sales | Returns | Target | Expected result |
| --- | ---: | ---: | ---: | ---: | --- |
| V01 | 8,000 | 210,000 | 6,000 | 120,000 | Net 204,000; achievement 170%; rate 8%; commission 16,320; bonus 2,000; total 26,320 |
| V02 | 5,000 | 40,000 | 0 | 100,000 | Achievement 40%; rate 0%; commission 0; bonus 0; total 5,000 |
| V03 | 5,000 | 75,000 | 0 | 100,000 | Achievement 75%; rate 2%; commission 1,500; bonus 0; total 6,500 |
| V04 | 5,000 | 100,000 | 0 | 100,000 | Achievement 100%; rate 5%; commission 5,000; bonus 0; total 10,000 |
| V05 | 5,000 | 120,000 | 0 | 100,000 | Achievement 120%; rate 5%; commission 6,000; bonus 0; total 11,000 |
| V06 | 5,000 | 150,000 | 0 | 100,000 | Achievement 150%; rate 8%; commission 12,000; bonus 2,000; total 19,000 |
| V07 | 8,000 | 100,000 | 15,000 | 80,000 | Return rate 15%; commission 4,250; deduction 2,125; final commission 2,125; total 10,125 |
| V08 | 8,000 | 100,000 | 10,000 | 80,000 | Return rate 10%; no deduction; commission 4,500; total 12,500 |
| V09 | 8,000 | 0 | 0 | 100,000 | No division by zero; achievement 0%; return rate 0%; commission and bonus 0; total 8,000 |
| V10 | 5,000 | 50,000 | 50,000 | 100,000 | Net sales 0; return rate 100%; commission and bonus 0; total 5,000 |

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
