using System.Data.Common;
using System.Text;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ATM_banking_system
{
    internal class Program
    {
        static int transactionStringIndex = 0;

        enum transactionType
        {
            deposite,withdraw
        }
        static void CreateAcount(string name,double PIN, Dictionary<string, double[]> accounts)
        {
            int accountNumber = new Random().Next();
            accounts.Add(name, [PIN,accountNumber,0, transactionStringIndex++]);
            Console.WriteLine("Welcome " + name + " your account number is : " + accountNumber);
        }
        static void UpdateTransactionHistory(transactionType transaction , StringBuilder transactionHistory , double amount , double balance) {
            transactionHistory.Append(DateTime.Now);
            if (transaction == transactionType.deposite)
                transactionHistory.Append(" Deposite ");
            else if (transaction == transactionType.withdraw)
                transactionHistory.Append(" Withdraw ");

            transactionHistory.Append("by amount : " + amount + " balance now : " + balance + "\n");

        }
        static void Main(string[] args)
        {
            string loginedUserName = "";
            Dictionary<string, double[]> accounts = new Dictionary<string, double[]>();
            // the value arr contains PIN[0] , Account number[1] , balance [2] and index of his transaction history[3] in transaction_history list
            List<StringBuilder> transaction_history = new List<StringBuilder>();
            bool logined = false;

            Console.WriteLine("Welcom in ATM Banking System , what type of service do you need ?");
            Console.WriteLine();

            while (true)
            { 
                Console.WriteLine();
                Console.WriteLine("1.Create a new account");
                Console.WriteLine("2.Log in using your account number");
                Console.WriteLine("3.Check balance");
                Console.WriteLine("4.Deposit money");
                Console.WriteLine("5.Withdraw money");
                Console.WriteLine("6.View transaction history");
                Console.WriteLine("7.Exit");
                Console.Write("Enter a number : ");
                string choosedOne = Console.ReadLine();
                int choise;
                bool validInt = int.TryParse(choosedOne, out choise);
                if (!validInt)
                {
                    Console.WriteLine("enter an integer!");
                    Console.WriteLine();
                    continue;
                }

                if (choise > 7 || choise < 1)
                {
                    Console.WriteLine("Invalid Number!");
                }
                else if (choise == 1)
                {
                    Console.Write("Enter your name : ");
                    string name = Console.ReadLine();
                    Console.Write("Enter your PIN number : ");
                    string input = Console.ReadLine();
                    while (input.Length != 4)
                    {
                        Console.WriteLine("wrong PIN number , enter a valid one or press 1 to exit ");
                        input = Console.ReadLine();
                        if (int.Parse(input) == 1)
                            return;
                    }
                    double PIN = double.Parse(input);
                    // add transaction history element for the new customer
                    StringBuilder s = new StringBuilder("");
                    transaction_history.Add(s);
                    CreateAcount(name, PIN, accounts);
                }
                else if (choise == 2)
                {
                    Console.Write("Please enter your account number : ");
                    double input1 = double.Parse(Console.ReadLine());
                    Console.Write("Your PIN : ");
                    double input2 = double.Parse(Console.ReadLine());
                    foreach(var acc in accounts)
                    {
                        if (acc.Value[0]==input2 & acc.Value[1] == input1)
                        {
                            logined = true;
                            loginedUserName = acc.Key;
                            Console.WriteLine();
                            Console.WriteLine("Welcome " + acc.Key + " how can we serve you?");
                            break;
                        }
                        Console.WriteLine("User not Found!");
                    }

                }
                else if (choise == 3)
                {
                    if (!logined)
                    {
                        Console.WriteLine();
                        Console.WriteLine("you must login first!");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("your balance is : " + accounts[loginedUserName][2]);
                        continue;

                    }
                }
                else if (choise == 4)
                {
                    if (!logined)
                    {
                        Console.WriteLine();
                        Console.WriteLine("you must login first!");
                        continue;
                    }
                    else
                    {

                        Console.WriteLine();
                        Console.Write("Enter the amount you want to deposite : ");
                        double amount = double.Parse(Console.ReadLine());
                        accounts[loginedUserName][2] += Math.Abs(amount);
                        
                        transactionType transaction = transactionType.deposite;
                        UpdateTransactionHistory(transaction, transaction_history[(int)accounts[loginedUserName][3]],amount, accounts[loginedUserName][2]);
                        Console.WriteLine();
                        Console.Write("Deposite Done! your balance now is : "+ accounts[loginedUserName][2]);

                    }


                }
                else if (choise == 5)
                {
                    if (!logined)
                    {
                        Console.WriteLine();
                        Console.WriteLine("you must login first!");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.Write("Enter the amount you want to withdraw : ");
                        double amount = double.Parse(Console.ReadLine());
                        if (accounts[loginedUserName][2] < amount)
                            Console.Write("your balance is less than this!");
                        else
                        {
                            accounts[loginedUserName][2] -= amount;
                            transactionType transaction = transactionType.withdraw;
                            UpdateTransactionHistory(transaction, transaction_history[(int)accounts[loginedUserName][3]], amount, accounts[loginedUserName][2]);
                            Console.WriteLine();
                            Console.Write("withdraw Done! your balance now is : " + accounts[loginedUserName][2]);
                        }

                    }

                }
                else if (choise == 6)
                {
                    if (!logined)
                    {
                        Console.WriteLine();
                        Console.WriteLine("you must login first!");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine(transaction_history[(int)accounts[loginedUserName][3]]);

                    }

                }
                else if (choise == 7)
                {
                    logined = false;
                    return;
                }
            }





        }
    }
}
