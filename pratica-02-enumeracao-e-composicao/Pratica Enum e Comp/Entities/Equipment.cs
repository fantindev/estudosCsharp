using System;
using System.Collections.Generic;
using System.Text;

namespace Pratica_Enum_e_Comp.Entities
{
    internal class Equipment
    {
       

        public string Name { get; set; }

        public double DailyPrice { get; set; }


        public Equipment()
        {
        }

        public Equipment(string name, double dailyPrice)
        {
            Name       = name;
            DailyPrice = dailyPrice;
        }


    }
}
