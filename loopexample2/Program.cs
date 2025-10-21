using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loopexample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double balance = 1000;
            int choice = 0;

            while (choice != 4)
            {
                //  Console.Clear();
                //  Console.WriteLine("======ATM menu=========");
                //  Console.WriteLine("1. Check your balance");
                //  Console.WriteLine("2. Deposit");
                //  Console.WriteLine("3. withdraw");
                //  Console.WriteLine("4. Exit");

                //  Console.Write("\nEnter your choice: ");
                //  choice = Convert.ToInt32(Console.ReadLine());

                //  Console.Clear() ;

                //  switch (choice)
                //  {
                //      case 1:
                //          Console.WriteLine($" Your balance is N{balance}");
                //          break;

                //      case 2:
                //          Console.Write("Enter deposit amount ");
                //          double deposit = Convert.ToDouble(Console.ReadLine());
                //          balance += deposit;
                //          Console.WriteLine($"N{deposit} deposited successfully! ");
                //          break;

                //      case 3:
                //          Console.Write("\nEnter withdrawal amount");
                //          double withdraw = Convert.ToDouble(Console.ReadLine());
                //          if (withdraw <= balance)
                //          {
                //              balance -= withdraw;
                //              Console.WriteLine($"{withdraw} withdrawn succesful ");

                //          }

                //          else
                //          {
                //              Console.WriteLine("insufficient funds");
                //          }
                //          break;

                //      case 4:
                //          Console.WriteLine("Thank you for banking with us");
                //          break;

                //      default:
                //          Console.WriteLine("Invalid code");
                //          break;
                //  }

                //System.Threading.Thread.Sleep(1500);



                //  }

                string passWord = " ";
                int attempts = 0;

                while (passWord != "coffee" && attempts < 3) ;
                {
                    Console.WriteLine("enter your password");
                    passWord = Console.ReadLine();
                }
            }
        }
    }
}