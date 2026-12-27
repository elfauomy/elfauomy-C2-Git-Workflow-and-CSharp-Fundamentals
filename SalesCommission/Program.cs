// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = netSales / monthlyTarget * 100m;
    decimal commissionRate;

    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100m)
    {
        commissionRate = 2m;
    }
    else if (targetAchievement < 150m)
    {
        commissionRate = 5m;
    }
    else
    {
        commissionRate = 8m;
    }

    decimal originalCommission = netSales * commissionRate / 100m;
    decimal returnRate = grossSales == 0m
        ? 0m
        : returnedProducts / grossSales * 100m;
    decimal commissionDeduction = returnRate > 10m
        ? originalCommission * 50m / 100m
        : 0m;
    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus =
        targetAchievement >= 150m && returnRate <= 5m
            ? 3000m
            : 0m;
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    string performanceStatus = targetAchievement switch
    {
        >= 150m => "Outstanding",
        >= 100m => "Target Achieved",
        >= 50m => "Below Target",
        _ => "Needs Improvement"
    };

    // ========== REPORT ==========
    Console.WriteLine(new string('=', 60));
    Console.WriteLine("           MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine(new string('=', 60));
    PrintText("Employee Name", employeeName);
    PrintMoney("Basic Salary", basicSalary);
    Console.WriteLine(new string('-', 60));
    PrintMoney("Monthly Target", monthlyTarget);
    PrintMoney("Gross Sales", grossSales);
    PrintMoney("Returned Products", returnedProducts);
    PrintMoney("Net Sales", netSales);
    PrintPercent("Target Achievement", targetAchievement);
    PrintText("Performance Status", performanceStatus);
    Console.WriteLine(new string('-', 60));
    PrintPercent("Return Rate", returnRate);
    Console.WriteLine($"{"Commission Rate",-24}: {commissionRate,15}%");
    PrintMoney("Original Commission", originalCommission);
    PrintMoney("Commission Deduction", commissionDeduction);
    PrintMoney("Final Commission", finalCommission);
    PrintMoney("Performance Bonus", performanceBonus);
    Console.WriteLine(new string('-', 60));
    PrintMoney("Final Compensation", finalCompensation);
    Console.WriteLine(new string('=', 60));
}
else
{
    Console.WriteLine(errorMessage);
}

void PrintText(string label, string value) => Console.WriteLine($"{label,-24}: {value,15}");
void PrintMoney(string label, decimal value) => Console.WriteLine($"{label,-24}: {value,15:N2} EGP");
void PrintPercent(string label, decimal value) => Console.WriteLine($"{label,-24}: {value,15:N2}%");