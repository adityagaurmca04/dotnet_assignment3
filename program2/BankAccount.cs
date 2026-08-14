namespace Program2;

public class BankAccount
{
    public string AccountNumber { get; }
    public string HolderName { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber, string holderName, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        HolderName = holderName;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        Console.WriteLine($"Successfully deposited {amount:C}. New Balance: {Balance:C}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) return;
        if (amount > Balance)
        {
            Console.WriteLine($"Insufficient balance. Cannot withdraw {amount:C} from {Balance:C}.");
            return;
        }
        Balance -= amount;
        Console.WriteLine($"Successfully withdrew {amount:C}. Remaining Balance: {Balance:C}");
    }

    public void DisplayAccountDetails()
    {
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Holder Name: {HolderName}");
        Console.WriteLine($"Current Balance: {Balance:C}");
    }
}
