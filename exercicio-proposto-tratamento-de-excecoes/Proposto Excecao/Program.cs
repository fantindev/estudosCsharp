using System.Globalization;
using Proposto_Excecao.Entities.Exceptions;
using Proposto_Excecao.Entities;
using System.Transactions;


namespace Proposto_Excecao
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.WriteLine("Enter account data");
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());
                Console.Write("Holder: ");
                string name = Console.ReadLine();
                Console.Write("Initial balance: ");
                double balance = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
                Console.Write("Withdraw limit: ");
                double withdrawLimit = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);

                Account account = new Account(number, name, balance, withdrawLimit);

                Console.Write("Enter amount for withdraw: ");
                double witdrawValue = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);

                account.Ammount(witdrawValue);
                Console.WriteLine($"New balance: {account.Balance}");
            }

            catch (FormatException e)
            {
                Console.WriteLine($"Error in format: {e.Message}");
            }
            catch (DomainExceptions e)
            {
                Console.WriteLine($"Error in witdraw: {e.Message}");
            }
            catch (Exception e) 
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
            }
            
        }
    }
}
