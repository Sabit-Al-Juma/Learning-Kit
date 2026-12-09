using System;

class BankAccount
{
    public string accountNumber;
    public string ownerName;
    public double Balance;

    public BankAccount(
        string accountNumber,
        string ownerName,
        double Balance
        )
    {
    this.accountNumber=accountNumber;
    this.ownerName=ownerName;
    this.Balance=Balance;
    }

public void Deposit(int amount) {
    Balance = Balance + amount;
    Console.WriteLine("AccNumber: "+ accountNumber+"and Owner Name is :"+ ownerName+" Total Balance: " + Balance);
}
public void Withdraw(int amount)
{
        if (Balance - amount < 0)
        {
            Console.WriteLine("Insufficient Balance");
        }
        else
        {
            Balance = Balance - amount;
            Console.WriteLine("AccNumber: " + accountNumber + "and Owner Name is :" + ownerName + " Total Balance: " + Balance);
        }
}

}


class program
{
    static void Main(string[] args)
    {
        BankAccount b1 = new BankAccount(
            "74638288483",
            "Pirate Hunter Zoro",
            456.98
            );

        b1.Deposit(50);
        b1.Withdraw(530);


    }
}