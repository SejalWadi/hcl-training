
using System;

// ENUM
enum AccountType
{
    Saving = 1,
    Current = 2
}

// RBI INTERFACE
interface IRBI
{
    void calculateInterface();
}

// PARENT CLASS
class BankAccount
{
    protected int accountNo;
    protected string name;
    protected double balance;

    // Constructor
    public BankAccount() : this(0, "", 0)
    {
    }

    public BankAccount(int accountNo, string name, double balance)
    {
        this.accountNo = accountNo;
        this.name = name;
        this.balance = balance;
    }

    // Input customer data
    public virtual void inputdata()
    {
        Console.Write("Enter Account Number: ");
        accountNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        name = Console.ReadLine() ?? "";

        Console.Write("Enter Initial Balance: ");
        balance = Convert.ToDouble(Console.ReadLine());
    }

    // Display customer data
    public void displaydata()
    {
        Console.WriteLine("\n----- CUSTOMER DETAILS -----");
        Console.WriteLine("Account Number: " + accountNo);
        Console.WriteLine("Customer Name: " + name);
        Console.WriteLine("Balance: Rs. " + balance);
    }

    // Deposit
    public void deposit()
    {
        Console.Write("Enter deposit amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Amount deposited successfully!");
            Console.WriteLine("Updated Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }
    }

    // Virtual withdrawal
    public virtual void withdraw()
    {
        Console.Write("Enter withdrawal amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine("Remaining Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Insufficient balance or invalid amount!");
        }
    }
}

// SAVING ACCOUNT
class SavingAccount : BankAccount, IRBI
{
    // Bank interest rate
    public virtual double InterestRate
    {
        get { return 4; }
    }

    // Minimum balance validation
    public override void inputdata()
    {
        base.inputdata();

        while (balance < 1000)
        {
            Console.WriteLine("Minimum initial balance must be Rs. 1000.");
            Console.Write("Enter balance again: ");
            balance = Convert.ToDouble(Console.ReadLine());
        }
    }

    // Withdrawal overriding
    public override void withdraw()
    {
        Console.Write("Enter withdrawal amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0 && balance - amount >= 1000)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine("Remaining Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Withdrawal denied!");
            Console.WriteLine("Minimum balance of Rs. 1000 must be maintained.");
        }
    }

    // RBI interface implementation
    public void calculateInterface()
    {
        double rbiMinimumRate = 3;

        if (InterestRate >= rbiMinimumRate)
        {
            double interest = balance * InterestRate / 100;
            balance += interest;

            Console.WriteLine("Saving Account Interest Rate: " + InterestRate + "%");
            Console.WriteLine("Interest Amount: Rs. " + interest);
            Console.WriteLine("Updated Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Interest rate is below the assumed RBI minimum!");
        }
    }
}

// CURRENT ACCOUNT
class CurrentAccount : BankAccount, IRBI
{
    public virtual double InterestRate
    {
        get { return 2; }
    }

    // RBI interface implementation
    public void calculateInterface()
    {
        double rbiMinimumRate = 2;

        if (InterestRate >= rbiMinimumRate)
        {
            double interest = balance * InterestRate / 100;
            balance += interest;

            Console.WriteLine("Current Account Interest Rate: " + InterestRate + "%");
            Console.WriteLine("Interest Amount: Rs. " + interest);
            Console.WriteLine("Updated Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Interest rate is below the assumed RBI minimum!");
        }
    }
}

// MULTILEVEL INHERITANCE
// Interest1 inherits SavingAccount
class Interest1 : SavingAccount
{
    public override double InterestRate
    {
        get { return 4; }
    }
}

// Interest2 inherits CurrentAccount
class Interest2 : CurrentAccount
{
    public override double InterestRate
    {
        get { return 2; }
    }
}

// MAIN CLASS
class Program
{
    static void Main()
    {
        BankAccount account;
        AccountType type;

        Console.WriteLine("===== BANK MANAGEMENT SYSTEM =====");

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Saving Account");
        Console.WriteLine("2. Current Account");

        Console.Write("Enter your choice: ");
        int accountChoice = Convert.ToInt32(Console.ReadLine());

        type = (AccountType)accountChoice;

        // Object creation
        switch (type)
        {
            case AccountType.Saving:
                account = new Interest1();
                Console.WriteLine("\nSaving Account Selected!");
                break;

            case AccountType.Current:
                account = new Interest2();
                Console.WriteLine("\nCurrent Account Selected!");
                break;

            default:
                Console.WriteLine("Invalid account type!");
                return;
        }

        int choice;

        while (true)
        {
            Console.WriteLine("\n========== BANK MENU ==========");
            Console.WriteLine("1. Input Customer Data");
            Console.WriteLine("2. Show Customer Data");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdrawal");
            Console.WriteLine("5. Calculate Interest");
            Console.WriteLine("6. Exit");

            Console.Write("\nEnter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    account.inputdata();
                    break;

                case 2:
                    account.displaydata();
                    break;

                case 3:
                    account.deposit();
                    break;

                case 4:
                    account.withdraw();
                    break;

                case 5:
                    IRBI rbi = (IRBI)account;
                    rbi.calculateInterface();
                    break;

                case 6:
                    Console.WriteLine("Thank you for using our bank!");
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }
        }
    }
}
