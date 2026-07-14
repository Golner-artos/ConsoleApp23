using System;
using System.Threading;

class BankAccount
{
    private int balance;
    private readonly object locker = new object();

    public BankAccount(int startBalance)
    {
        balance = startBalance;
    }

    public void Withdraw(string client, int amount)
    {
        Monitor.Enter(locker);

        try
        {
            Console.WriteLine($"{client} пытается снять {amount} грн.");

            if (balance >= amount)
            {
                Thread.Sleep(1000); 

                balance -= amount;
                Console.WriteLine($"{client} успешно снял {amount} грн. Остаток: {balance} грн.");
            }
            else
            {
                Console.WriteLine($"{client}: недостаточно средств. Остаток: {balance} грн.");
            }
        }
        finally
        {
            Monitor.Exit(locker);
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount(1000);
        Thread client1 = new Thread(() => account.Withdraw("Клиент 1", 700));
        Thread client2 = new Thread(() => account.Withdraw("Клиент 2", 500));
        client1.Start();
        client2.Start();
        client1.Join();
        client2.Join();
        Console.WriteLine("Операции завершены.");
    }
}
