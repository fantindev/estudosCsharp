using Pratica_Enum_e_Comp.Entities;
using Pratica_Enum_e_Comp.Entities.Enum;
using System.Globalization;

namespace Pratica_Enum_e_Comp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter customer data:");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Status: ");
            RentalStatus status = Enum.Parse<RentalStatus>(Console.ReadLine());
            Console.Write("How many items to this rental? ");
            int quantity = int.Parse(Console.ReadLine());
            DateTime moment = DateTime.Now;
            Customer customer = new Customer(name, email, phone);
            Rental rental = new Rental(moment, status, customer);

            for (int i = 1; i <= quantity; i++)
            {
                Console.WriteLine($"Enter #{i} item data:");
                Console.WriteLine(status);
                Console.Write("Equipment name: ");
                string equipName = Console.ReadLine();
                Console.Write("Daily Price: ");
                double equipPrice = double.Parse(Console.ReadLine(),  CultureInfo.InvariantCulture);
                Console.Write("Quantity: ");
                int equipQuantity = int.Parse(Console.ReadLine());
                Console.Write("Enter Rental Days: ");
                int equipDays = int.Parse(Console.ReadLine());
                Equipment equipment = new Equipment(equipName, equipPrice);
                RentalItem rentalItem = new RentalItem(equipQuantity, equipDays, equipPrice,equipment);
                rental.AddItem(rentalItem);
            }
            Console.WriteLine("Rental Summary: ");
            Console.WriteLine(rental);


        }
    }
}
