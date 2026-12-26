using Microsoft.VisualBasic;
using System.Globalization;

namespace Project2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Application Date (dd/MM/yyyy): ");

            string input = Console.ReadLine();
            Console.Write("Please enter your name:");
            string name = Console.ReadLine();
            name = name.Trim().ToUpper();
            Console.Write("Please enter your id:");
            string id = Console.ReadLine();
            id = id.Trim();
            Console.Write("Please enter your email:");
            string email = Console.ReadLine();
            email = email.Trim().ToLower();
            Console.Write("Please enter your Date of Birth (dd/MM/yyyy): ");

            if (!DateOnly.TryParseExact(Console.ReadLine(),
                "dd/MM/yyyy", out DateOnly birthDate))
            {
                Console.WriteLine("Invalid Date of Birth");
                return;
            }
            Console.Write("Please enter the Employment start date :");
            DateOnly employeestart = DateOnly.ParseExact(Console.ReadLine(), "dd/MM/yyyy");
            Console.Write("Please enter Monthly net income :");
            string income = Console.ReadLine();
            Console.Write("Please enter Monthly living expenses: ");
            string expenses = Console.ReadLine();
            Console.Write("please enter Existing monthly debt\r\npayments :");
            string debtPayments = Console.ReadLine();
            Console.Write("Please enter Requested amount :");
            string requestedAmount = Console.ReadLine();
            Console.Write("Please enter the Duration (in months) :");
            string duration = Console.ReadLine();
            Console.Write("please enter Annual interest rate :");
            string interestRate = Console.ReadLine();










            if (!DateOnly.TryParseExact(input, "dd/MM/yyyy",out DateOnly AppDate))
            {
                Console.WriteLine("Invalid Application Date");
                return;
            }
           
            if (id.Length != 14 || !long.TryParse(id, out _))
            {
                Console.WriteLine(". Error: National identification number must contain exactly 14 digits");
                return;
            }
           
            if (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("Invalid email");
                return;
            }
            int index = email.IndexOf("@");
            string provider = email.Substring(index + 1);
           
            if (birthDate > AppDate)
            {
                Console.WriteLine("Error: Date of birth cannot be in the future");
                return;
            }
            int age = AppDate.Year - birthDate.Year;

            if(AppDate.Month < birthDate.Month || (AppDate.Month == birthDate.Month && AppDate.Day < birthDate.Day))
            {
                age--;
            }

            string subID = id.Substring(10);
            string maskId = "";
            for(int i = 0; i < 10; i++)
            {
                maskId += "*";
            }
            maskId += subID;

            string customerReference = "LN-"+AppDate.ToString("yyyyMMdd")+"-"+subID;
            
            if (employeestart > AppDate)
            {
                Console.WriteLine("Error: Employment start date cannot be in the future");
                return;
            }
           

            if (employeestart < birthDate)
            {
                Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
                return;
            }
            
           
            if(!decimal.TryParse(income, out decimal monthlyIncome) || monthlyIncome <= 0)
            {
                Console.WriteLine("Error: Monthly net income must be greater than zero.");
                return;
            }
            
            if (!decimal.TryParse(expenses, out decimal monthlyExpenses) || monthlyExpenses <0)
            {
                Console.WriteLine(". Error: Monthly living expenses cannot be negative.");
                return;
            }
           
            if (!decimal.TryParse(debtPayments, out decimal monthlyDebtPayments) || monthlyDebtPayments < 0)
            {
                Console.WriteLine("Error: Existing monthly debt payments cannot be negative");
                return;
            }
            
            if (!decimal.TryParse(requestedAmount, out decimal monthlyRequestedAmount) || monthlyRequestedAmount <= 0)
            {
                Console.WriteLine(" Error: Requested financing amount must be greater than zero");
                return;
            }
            
            if (!int.TryParse(duration, out int loanDuration) || loanDuration <= 0)
            {
                Console.WriteLine("Error: Financing duration must be greater than zero.");
                return;
            }
            
            if(!decimal.TryParse(interestRate, out decimal annualInterestRate) || annualInterestRate < 0)
            {
                Console.WriteLine("Error: Annual interest rate cannot be negative.");
                return;
            }
            int EmploymentDuration = (AppDate.Year-employeestart.Year)*12+ (AppDate.Month - employeestart.Month);
           if(AppDate.Day < employeestart.Day)
            {
                EmploymentDuration--;
            }
            decimal Disposableincomeb = monthlyIncome - monthlyExpenses - monthlyDebtPayments;
            decimal ratiodept = (monthlyDebtPayments / monthlyIncome)*100;

            decimal totalInterest = (monthlyRequestedAmount*annualInterestRate * loanDuration) / (12 * 100);

            decimal Monthlyinstallment=(monthlyRequestedAmount + totalInterest) / loanDuration;
            decimal Totalrepayment = monthlyRequestedAmount + totalInterest;
            decimal Monthlyinstallmentr;
            decimal monthlyrate = (annualInterestRate / 12) / 100;


            if (annualInterestRate == 0)
            {
                Monthlyinstallmentr = monthlyRequestedAmount / loanDuration;
            }
            else
            {
                // search the function Math.Pow() to calculate the power of a number

                double pow = Math.Pow(1 + (double)monthlyrate, loanDuration);

                Monthlyinstallmentr =
                    (monthlyRequestedAmount * monthlyrate * (decimal)pow)
                    / ((decimal)pow - 1);
            }
            decimal totalMonthlyDebt = monthlyDebtPayments + Monthlyinstallmentr;

            decimal updatedDTI = (totalMonthlyDebt / monthlyIncome) * 100;

            decimal remainingMonthlyIncome = monthlyIncome - monthlyExpenses - totalMonthlyDebt;

            bool isapproved = true;
            if (age<21 || age > 60)
            {
                Console.WriteLine("Customer age must be between 21 and 60\r\nyears");
                isapproved = false;
            }
            if(monthlyIncome<5000)
            {
                Console.WriteLine("Monthly income must be at least 5000.");
                isapproved = false;     
                
            }
            if(EmploymentDuration < 6)
            {
                Console.WriteLine("Employment duration must be at least 6 months.");
                isapproved = false;
            }
            if(monthlyRequestedAmount > 500000)
            {
                Console.WriteLine("Requested financing amount must not exceed 500,000.00 EGP.");
                isapproved = false;
            }
            if(updatedDTI>40)
            {
                Console.WriteLine("Updated debt-to-income ratio must not exceed 40.00%.");
                isapproved = false;
            }
            if (remainingMonthlyIncome < 2000)
            {
                Console.WriteLine("Remaining monthly income must be at least\r\n2,000.00 EGP");
                isapproved = false;
            }
            if(isapproved)
            {
                Console.WriteLine("Loan Application Approved");
            }
            else
            {
                Console.WriteLine("Loan Application Rejected");
            }
            string riskLevel = "";
            if(updatedDTI <= 20)
            {
                riskLevel = "Low Risk";
            }
            else if (updatedDTI >20&&updatedDTI <= 30)
            {
                riskLevel = "Medium Risk";
            }
            else if(updatedDTI > 30 && updatedDTI <= 40)
            {
                riskLevel = "High Risk";
            }
            else
            {
                riskLevel = "Unacceptable Risk";
            }
            decimal openingBalance = monthlyRequestedAmount;
            decimal totalInterestR = 0;

            if (isapproved)
            {
                Console.WriteLine("Repayment Schedule");
                Console.WriteLine("Month | Due Date | Opening Balance | Payment | Interest | Principal | Closing Balance");
            }

            for (int i = 1; i <= loanDuration; i++)
            {
                decimal interest = openingBalance * monthlyrate;

                decimal payment = Monthlyinstallmentr;

                if (i == loanDuration)
                {
                    payment = openingBalance + interest;
                }

                decimal principal = payment - interest;

                decimal closingBalance = openingBalance - principal;

                totalInterestR += interest;

                if (isapproved)
                {
                    DateOnly dueDate = AppDate.AddMonths(i);

                    Console.WriteLine($"{i} | {dueDate:dd/MM/yyyy} | {openingBalance:F2} | {payment:F2} | {interest:F2} | {principal:F2} | {closingBalance:F2}");
                }

                openingBalance = closingBalance;
            }

            decimal totalRepaymentR = monthlyRequestedAmount + totalInterestR;
            //research the Math.Abs() function to calculate the absolute value of a number
            decimal installmentDifference = Math.Abs(
    Monthlyinstallment - Monthlyinstallmentr);

            decimal interestDifference = Math.Abs(
                totalInterest - totalInterestR);

            decimal repaymentDifference = Math.Abs(
                Totalrepayment - totalRepaymentR);

            string lowerCost;

            if (Totalrepayment < totalRepaymentR)
            {
                lowerCost = "Flat Interest";
            }
            else if (Totalrepayment > totalRepaymentR)
            {
                lowerCost = "Reducing Balance";
            }
            else
            {
                lowerCost = "Both plans cost the same";
            }
            Console.WriteLine("========================================");
            Console.WriteLine("       SMART LOAN FINANCING REPORT");
            Console.WriteLine("========================================");

            Console.WriteLine($"Customer Reference: {customerReference}");
            Console.WriteLine($"Application Date: {AppDate:dd/MM/yyyy}");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("CUSTOMER INFORMATION");

            Console.WriteLine($"Full Name: {name}");
            Console.WriteLine($"National ID: {maskId}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Email Provider: {provider}");
            Console.WriteLine($"Date of Birth: {birthDate:dd/MM/yyyy}");
            Console.WriteLine($"Age: {age} years");
            Console.WriteLine($"Employment Start Date: {employeestart:dd/MM/yyyy}");
            Console.WriteLine($"Employment Duration: {EmploymentDuration} months");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("REQUESTED FINANCING");

            Console.WriteLine($"Requested Amount: {monthlyRequestedAmount:F2} EGP");
            Console.WriteLine($"Duration: {loanDuration} months");
            Console.WriteLine($"Annual Interest Rate: {annualInterestRate:F2}%");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("FINANCIAL ASSESSMENT");

            Console.WriteLine($"Monthly Net Income: {monthlyIncome:F2} EGP");
            Console.WriteLine($"Monthly Living Expenses: {monthlyExpenses:F2} EGP");
            Console.WriteLine($"Existing Monthly Debt: {monthlyDebtPayments:F2} EGP");
            Console.WriteLine($"Disposable Income: {Disposableincomeb:F2} EGP");
            Console.WriteLine($"Current DTI: {ratiodept:F2}%");
            Console.WriteLine($"Total Monthly Debt: {totalMonthlyDebt:F2} EGP");
            Console.WriteLine($"Updated DTI: {updatedDTI:F2}%");
            Console.WriteLine($"Remaining Monthly Income: {remainingMonthlyIncome:F2} EGP");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("FLAT INTEREST PLAN");

            Console.WriteLine($"Monthly Installment: {Monthlyinstallment:F2} EGP");
            Console.WriteLine($"Total Interest: {totalInterest:F2} EGP");
            Console.WriteLine($"Total Repayment: {Totalrepayment:F2} EGP");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("REDUCING BALANCE PLAN");

            Console.WriteLine($"Monthly Installment: {Monthlyinstallmentr:F2} EGP");
            Console.WriteLine($"Total Interest: {totalInterestR:F2} EGP");
            Console.WriteLine($"Total Repayment: {totalRepaymentR:F2} EGP");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("FINANCING PLANS COMPARISON");

            Console.WriteLine($"Installment Difference: {installmentDifference:F2} EGP");
            Console.WriteLine($"Interest Difference: {interestDifference:F2} EGP");
            Console.WriteLine($"Repayment Difference: {repaymentDifference:F2} EGP");
            Console.WriteLine($"Lower Total Cost: {lowerCost}");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("RISK AND ELIGIBILITY");

            Console.WriteLine($"Risk Level: {riskLevel}");

            if (isapproved)
            {
                Console.WriteLine("Application Decision: APPROVED");

                DateOnly firstPaymentDate = AppDate.AddMonths(1);
                DateOnly finalPaymentDate = AppDate.AddMonths(loanDuration);

                Console.WriteLine($"First Payment Date: {firstPaymentDate:dd/MM/yyyy}");
                Console.WriteLine($"Final Payment Date: {finalPaymentDate:dd/MM/yyyy}");
            }
            else
            {
                Console.WriteLine("Application Decision: REJECTED");
            }

            Console.WriteLine("========================================");





        }
    }
}
