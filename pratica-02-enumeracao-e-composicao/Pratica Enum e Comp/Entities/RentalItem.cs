using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Pratica_Enum_e_Comp.Entities
{
    internal class RentalItem
    {
       

        public int Quantity { get; set; }

        public int Days { get; set; }

        public Equipment Equipment { get; set; }

        public double DailyPrice { get; set; }

        public RentalItem()
        {
        }

        

        public RentalItem(int quantity, int days, double dailyPrice, Equipment equipment)
        {
            Equipment = equipment;
            Quantity = quantity;
            Days = days;
            DailyPrice = dailyPrice;
        }

        public double SubTotal()
        {
            return Quantity * DailyPrice * Days;
        }

        public override string ToString() 
        {
            return $"{Equipment.Name}, ${DailyPrice:F2}/day, Quantity: {Quantity},Days: {Days}, Sutotal: ${SubTotal():F2} ";

        }

    }
}
