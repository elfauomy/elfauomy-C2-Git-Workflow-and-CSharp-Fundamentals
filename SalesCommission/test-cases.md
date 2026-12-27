# Business Test Cases (1–16)

Default basic salary: 8,000.00 EGP (unless specified). All amounts in EGP.

## Valid & Boundary Cases (1–10)

| # | Case | Gross | Returned | Target | Net | Achiev. | Return | Rate | Deduction | Final Comm. | Bonus | Final Comp. | Status | Result |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|---|
| 1 | Sample (Mona) | 210,000 | 6,000 | 120,000 | 204,000 | 170.00% | 2.86% | 8% | 0.00 | 16,320.00 | 2,000.00 | 26,320.00 | Outstanding | Pass |
| 2 | Just below 50% | 49,990 | 0 | 100,000 | 49,990 | 49.99% | 0.00% | 0% | 0.00 | 0.00 | 0.00 | 8,000.00 | Needs Improvement | Pass |
| 3 | Exactly 50% | 50,000 | 0 | 100,000 | 50,000 | 50.00% | 0.00% | 2% | 0.00 | 1,000.00 | 0.00 | 9,000.00 | Below Target | Pass |
| 4 | Exactly 100% | 100,000 | 0 | 100,000 | 100,000 | 100.00% | 0.00% | 5% | 0.00 | 5,000.00 | 0.00 | 13,000.00 | Target Achieved | Pass |
| 5 | 140%: no bonus | 140,000 | 0 | 100,000 | 140,000 | 140.00% | 0.00% | 5% | 0.00 | 7,000.00 | 0.00 | 15,000.00 | Target Achieved | Pass |
| 6 | Exactly 150% | 150,000 | 0 | 100,000 | 150,000 | 150.00% | 0.00% | 8% | 0.00 | 12,000.00 | 2,000.00 | 22,000.00 | Outstanding | Pass |
| 7 | Exactly 5% returns | 200,000 | 10,000 | 100,000 | 190,000 | 190.00% | 5.00% | 8% | 0.00 | 15,200.00 | 2,000.00 | 25,200.00 | Outstanding | Pass |
| 8 | Exactly 10% returns | 200,000 | 20,000 | 100,000 | 180,000 | 180.00% | 10.00% | 8% | 0.00 | 14,400.00 | 0.00 | 22,400.00 | Outstanding | Pass |
| 9 | 15% returns: penalty | 200,000 | 30,000 | 100,000 | 170,000 | 170.00% | 15.00% | 8% | 6,800.00 | 6,800.00 | 0.00 | 14,800.00 | Outstanding | Pass |
| 10 | Zero sales | 0 | 0 | 100,000 | 0 | 0.00% | 0.00% | 0% | 0.00 | 0.00 | 0.00 | 8,000.00 | Needs Improvement | Pass |

## Invalid Data Cases (11–16)

| # | Salary | Gross | Returned | Target | Expected Output (No Report) | Result |
|---:|---:|---:|---:|---:|---|---|
| 11 | -500 | 100,000 | 0 | 100,000 | Error: Basic salary cannot be negative. | Pass |
| 12 | 8,000 | -1,000 | 0 | 100,000 | Error: Gross sales cannot be negative. | Pass |
| 13 | 8,000 | 100,000 | -500 | 100,000 | Error: Returned products value cannot be negative. | Pass |
| 14 | 8,000 | 50,000 | 60,000 | 100,000 | Error: Returned products value cannot exceed gross sales. | Pass |
| 15 | 8,000 | 100,000 | 0 | 0 | Error: Monthly target must be greater than zero. | Pass |
| 16 | 8,000 | 100,000 | 0 | -5,000 | Error: Monthly target must be greater than zero. | Pass |
