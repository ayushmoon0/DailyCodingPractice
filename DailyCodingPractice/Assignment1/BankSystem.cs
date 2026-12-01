using System;
class BankSystem
{
    static void Main()
    {

        int bal = 10000;
        int depAmt = 0;
        int witdrw = 0;
        while (true)
        {
            Console.WriteLine("\nEnter an Operation: ");
            Console.WriteLine("1.Check Balance\n2.Deposit\n3.Withdraw\n4.Exit");
            int choice = int.Parse(Console.ReadLine()!);
            switch (choice)
            {
                case 1:
                    {
                        Console.WriteLine("==============\nCheck Balance\n==============");
                        Console.WriteLine("Your Balance:$" + bal + " :)");
                    }
                    break;
                case 2:
                    {
                        Console.WriteLine("===========\nDeposit\n===========");
                        Console.WriteLine("Deposit Amount:$");
                        depAmt = int.Parse(Console.ReadLine());
                        bal += depAmt;
                        Console.WriteLine(depAmt + "$ Deposited Successfully! :)");
                    }
                    break;
                case 3:
                    {
                        Console.WriteLine("===========\nWithdraw\n===========");
                        Console.WriteLine("Withdraw Amount:$");
                        witdrw = int.Parse(Console.ReadLine());
                        if (witdrw <= bal)
                        {
                            bal -= witdrw;
                            Console.WriteLine(witdrw + "$ Withdrawn Successfully! :)");
                        }
                        else
                        {
                            Console.WriteLine("Fuck You!!\nInsufficient Fund! :(");
                        }
                    }
                    break;
                case 4:
                    Console.WriteLine("Exiting.. :)");
                    return;
            }
        }
    }
}