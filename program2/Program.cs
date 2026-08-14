using System;
using Program2;

Console.WriteLine("========================================");
Console.WriteLine("        ASSIGNMENT 2: BANKACCOUNT       ");
Console.WriteLine("========================================\n");

BankAccount account = new BankAccount("123456789", "Alice Smith", 1000.00m);
account.DisplayAccountDetails();
account.Deposit(500.00m);
account.Withdraw(300.00m);
account.Withdraw(1500.00m);

Console.WriteLine("\n========================================");
