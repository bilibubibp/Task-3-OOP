using System;

class BankAccount
{
    private string owner;
    private double balance;

    public string Owner
    {
        get { return owner; }
        set { owner = value; }
    }

    public double Balance
    {
        get { return balance; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Баланс не может быть отрицательным!");
            }
            else
            {
                balance = value;
            }
        }
    }

    public BankAccount(string owner, double balance)
    {
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"{Owner}, баланс: {Balance}.");
        }
        else
        {
            Console.WriteLine("Сумма депозита должна быть больше 0!");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"{Owner}, баланс: {Balance}.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }
        else
        {
            Console.WriteLine("Сумма снятия должна быть больше 0!");
        }
    }
}

class Program3
{
    static void Main()
    {
        BankAccount account = new BankAccount("Иван", 1000);
        account.Deposit(500);
        account.Withdraw(500);
        account.Withdraw(2000);

        Console.ReadLine();
    }
}