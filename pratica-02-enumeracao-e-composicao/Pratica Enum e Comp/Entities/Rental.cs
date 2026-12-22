using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Pratica_Enum_e_Comp.Entities.Enum;

namespace Pratica_Enum_e_Comp.Entities
{
    internal class Rental
    {

        public DateTime Moment { get; set; }
        public RentalStatus Status { get; set; }

        public List<RentalItem> Item { get; set; } = new List<RentalItem>();

        public Customer Customer { get; set; }


        public Rental() 
        {

        }

        public Rental(DateTime moment, RentalStatus status, Customer customer)
        {
            Moment = moment;
            Status = status;
            Customer = customer;
        }

        public void AddItem(RentalItem item) 
        {
            Item.Add(item);
        }

        public void RemoveItem(RentalItem item) 
        {
            Item.Remove(item); 
        }

        public double Total()
        {
            double sum = 0;
            foreach (RentalItem item in Item) 
            {
                sum += item.SubTotal();
            }
            return sum;
        }



        public override string ToString() 
        {
            
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Rental moment: {Moment.ToString("dd/MM/yyyy HH:mm:ss")}");
            sb.AppendLine(Customer.ToString());
            sb.AppendLine("Rental Items: ");
            
            foreach (RentalItem item in Item)
            {
                sb.AppendLine(item.ToString());
            }
            sb.AppendLine($"Total Price: ${Total():F2}");
            return sb.ToString();
        }

    }
}
