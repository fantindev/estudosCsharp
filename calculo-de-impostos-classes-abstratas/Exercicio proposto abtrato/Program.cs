using Exercicio_proposto_abtrato.Entities;
using Exercicio_proposto_abtrato.Entities;
using System.Globalization;
using System.Collections.Generic;

namespace Exercicio_proposto_abtrato
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            List<Contribuiters> cont = new List<Contribuiters>();
            Console.Write("Enter the number of tax payers: ");
            int payers = int.Parse(Console.ReadLine());

            for (int i = 1; i <= payers; i++) 
            {

                Console.WriteLine($"Tax payer #{i} data:");
                Console.Write("Individual or Company (i/c) ?");
                char ic = char.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Anual Income: ");
                double anualIncome = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
                if (ic == 'i')
                {
                    Console.Write("Health expenditures: ");
                    double health = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
                    cont.Add(new FisicalPerson(name, anualIncome, health));
                }
                else
                {
                    Console.Write("Number of employees: ");
                    int emp = int.Parse(Console.ReadLine());
                    cont.Add(new Company(name, anualIncome, emp));
                }
            }
            double sum = 0.0;
            Console.WriteLine("Taxes PAID:");
            foreach (Contribuiters contribuiters in cont) 
            {

                Console.WriteLine($"{contribuiters.Name}: ${contribuiters.Taxes()}");
                sum += contribuiters.Taxes();

            }

            Console.Write("Total Taxes: ");
            Console.WriteLine(sum,CultureInfo.InvariantCulture);
             

        
        }
    }
}
