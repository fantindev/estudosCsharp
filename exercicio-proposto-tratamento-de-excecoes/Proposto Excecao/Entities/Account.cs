using System;
using System.Collections.Generic;
using System.Text;
using Proposto_Excecao.Entities.Exceptions;


namespace Proposto_Excecao.Entities
{
    internal class Account 
    {

        public int Number { get; set; }
        public string Holder { get; set; }
        public double Balance { get; set; }
        public double WitdrawLimit { get; set; }

        public double DepositValue { get; set; }

        public double WitdrawValue { get; set; }

        public Account () 
        {
        }

        public Account(int number, string holder, double balance, double witdrawLimit)
        { 
            Number = number;
            Holder = holder;
            Balance = balance;
            WitdrawLimit = witdrawLimit;

        
        }

        public void Ammount(double witdrawValue) 
        {

            if (witdrawValue <= WitdrawLimit && witdrawValue > Balance)
            {
                throw new DomainExceptions("The ammount exceeds the balance value");
            }
            else if (witdrawValue > WitdrawLimit)
            {
                throw new DomainExceptions("The ammount exceeds the witdraw limit value");
            }            
                Balance = Balance - witdrawValue;
            
        }

    }
}
