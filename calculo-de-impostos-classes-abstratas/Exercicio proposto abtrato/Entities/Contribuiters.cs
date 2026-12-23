using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Exercicio_proposto_abtrato.Entities
{
    internal abstract class Contribuiters
    {

        public string Name { get; set; }

        public double AnualIncome { get; set; }


        public Contribuiters() 
        {
        }


        public Contribuiters(string name, double anualIncome)
        {
            Name = name;
            AnualIncome = anualIncome;
        }


        public abstract double Taxes();


    }
}
