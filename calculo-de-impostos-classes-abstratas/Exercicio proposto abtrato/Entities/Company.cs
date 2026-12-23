using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_proposto_abtrato.Entities
{
    internal class Company : Contribuiters
    {

        public int Employer{ get; set; }



        public Company() 
        {
        }

        public Company (string name, double anualIncome, int employer) : base(name, anualIncome)
        {
            Employer = employer;
        }




        public override double Taxes()
        {
            if (Employer <= 10) 
            {

                return AnualIncome * 0.16;

            }
            else
            {
                return AnualIncome * 0.14;
            }



        }
    }
}
