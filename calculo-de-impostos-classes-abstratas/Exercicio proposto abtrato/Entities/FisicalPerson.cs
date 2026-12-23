using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_proposto_abtrato.Entities
{
    internal class FisicalPerson : Contribuiters
    {

        public double Health { get; set; }



        public FisicalPerson(string name, double anualIncome, double health) : base(name, anualIncome) 
        {

            Health = health;
        }

        public override double Taxes()
        {
           if (AnualIncome < 20000.00 && Health <= 0)
            {
                return AnualIncome * 0.15;
            }
            if (AnualIncome < 20000.00 && Health > 0)
            {
                return (AnualIncome * 0.15) - (Health * 0.5);
            }
            else if (AnualIncome >= 20000.00 && Health <= 0)
            {
                return AnualIncome * 0.25;
            }
            else 
            {
                return (AnualIncome * 0.25) - (Health * 0.5);
            }
        }
    }
}
