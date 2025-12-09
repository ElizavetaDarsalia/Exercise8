using System;

public class NegativeAmountException : Exception
{
    public NegativeAmountException(string message) : base(message) { }
}

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class BankAccount
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }
    
    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        Balance = initialBalance;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new NegativeAmountException("Amount must be positive");
        Balance += amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new NegativeAmountException("Amount must be positive");
        if (amount > Balance)
            throw new InsufficientFundsException("Not enough funds");
        Balance -= amount;
    }
}
class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter name: ");
            string owner = Console.ReadLine();
            
            Console.Write("Enter initial balance: ");
            decimal initialBalance = decimal.Parse(Console.ReadLine());
            
            BankAccount account = new BankAccount(owner, initialBalance);
            Console.WriteLine($"Account created for {owner}");
            
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Show Balance");
                Console.WriteLine("4. Exit");
                Console.Write("Choose (1-4): ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1": 
                        try
                        {
                            Console.Write("Enter amount to deposit: ");
                            decimal amount = decimal.Parse(Console.ReadLine());
                            account.Deposit(amount);
                            Console.WriteLine($"Deposit successful. New balance: {account.Balance}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Please enter a valid number");
                        }
                        catch (NegativeAmountException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        finally
                        {
                            Console.WriteLine("Deposit operation completed");
                        }
                        break;
                        
                    case "2": 
                        try
                        {
                            Console.Write("Enter amount to withdraw: ");
                            decimal amount = decimal.Parse(Console.ReadLine());
                            account.Withdraw(amount);
                            Console.WriteLine($"Withdrawal successful. New balance: {account.Balance}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Please enter a valid number");
                        }
                        catch (NegativeAmountException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        catch (InsufficientFundsException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        finally
                        {
                            Console.WriteLine("Withdrawal operation completed");
                        }
                        break;
                        
                    case "3": 
                        Console.WriteLine($"Balance for {account.Owner}: {account.Balance}");
                        break;
                        
                    case "4": 
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                        
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Invalid initial balance");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}