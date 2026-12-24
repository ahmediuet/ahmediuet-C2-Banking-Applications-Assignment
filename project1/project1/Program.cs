namespace project1
{
    internal class Program
    {
        static int balance = 15000;
        static int openingbalance = 15000;
        static int totalDeposits = 0;
        static int totalWithdrawals = 0;
        static int dailywithdrawn = 0;

        static int num200 = 20;
        static int num100 = 30;

        public static void CashWithdrawal(int amount)
        {
            if (amount < 100)
            {
                Console.WriteLine("Minimum withdrawal amount is 100.");
            }
            else if (amount > 5000)
            {
                Console.WriteLine("Maximum withdrawal amount is 5000.");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else if (dailywithdrawn + amount > 10000)
            {
                Console.WriteLine("Daily withdrawal limit exceeded.");
            }
            else if (amount % 100 != 0)
            {
                Console.WriteLine("Withdrawal amount must be a multiple of 100.");
            }
            else
            {
                int num200Needed = Math.Min(amount / 200, num200);

                int num100Needed = (amount - num200Needed * 200) / 100;

                if (num100Needed > num100)
                {
                    Console.WriteLine("ATM cannot dispense the exact amount.");
                }
                else
                {
                    balance -= amount;
                    dailywithdrawn += amount;
                    num200 -= num200Needed;
                    num100 -= num100Needed;
                    totalWithdrawals += amount;

                    Console.WriteLine("Withdrawal successful.");
                    Console.WriteLine($"200 EGP bills: {num200Needed}");
                    Console.WriteLine($"100 EGP bills: {num100Needed}");
                    Console.WriteLine($"Remaining balance: {balance}");
                }
            }
        }

        public static void DepositeCash(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Please enter a valid amount.");
            }
            else if (amount > 20000)
            {
                Console.WriteLine("Maximum deposit amount is 20000.");
            }
            else if (amount % 100 != 0)
            {
                Console.WriteLine("Deposit amount must be a multiple of 100.");
            }
            else
            {
                balance += amount;
                totalDeposits += amount;

                Console.WriteLine($"Deposit successful. New balance: {balance}");
            }
        }

        public static void CheckBalance()
        {
            Console.WriteLine($"Your current balance is: {balance}");
        }

        static void Main(string[] args)
        {
            int number = 1234;
            int count = 3;

            while (count > 0)
            {
                Console.Write("Please Enter the PIN: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int pin) && pin == number)
                {
                    Console.WriteLine("PIN is correct.");

                    while (true)
                    {
                        Console.WriteLine("1. Check Balance");
                        Console.WriteLine("2. Withdraw Cash");
                        Console.WriteLine("3. Deposit Cash");
                        Console.WriteLine("4. Exit");

                        Console.Write("Please select an option: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                CheckBalance();
                                break;

                            case "2":
                                Console.Write("Enter withdrawal amount: ");

                                if (int.TryParse(Console.ReadLine(), out int with))
                                {
                                    CashWithdrawal(with);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount.");
                                }

                                break;

                            case "3":
                                Console.Write("Enter deposit amount: ");

                                if (int.TryParse(Console.ReadLine(), out int dep))
                                {
                                    DepositeCash(dep);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount.");
                                }

                                break;

                            case "4":
                                Console.WriteLine("==== SESSION SUMMARY ====");
                                Console.WriteLine($"Opening Balance: {openingbalance}");
                                Console.WriteLine($"Total Withdrawals: {totalWithdrawals}");
                                Console.WriteLine($"Total Deposits: {totalDeposits}");
                                Console.WriteLine($"Final Balance: {balance}");

                                return;

                            default:
                                Console.WriteLine("Invalid option. Please try again.");
                                break;
                        }
                    }
                }
                else
                {
                    count--;

                    Console.WriteLine("Incorrect or invalid PIN.");
                    Console.WriteLine($"Remaining attempts: {count}");
                }
            }

            Console.WriteLine("You have exceeded the maximum number of attempts.");
        }
    }
}