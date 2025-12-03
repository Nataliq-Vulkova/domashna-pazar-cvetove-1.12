using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pazar_arrList
{
    internal class pazar
    {
        static void Main(string[] args)
        {
            ArrayList produkti = new ArrayList {"Чушки", "Домати", 2.20 , 5, 2, 1.5, 3.40, "Патладжани", 100};
            List<string> ime = new List<string>();
            List<int> kolichestvo = new List<int>();
            List<double> cena = new List<double>();
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"{"Продукт",-10} {"Количество",15} {"Цена",19}{"Общо", 23}");
            Console.ResetColor();
            foreach (var pr in produkti)
            {
                if (pr is string)
                {
                    ime.Add(pr.ToString());
                }
                if (pr is int)
                {
                    kolichestvo.Add(int.Parse(pr.ToString()));
                }
                if (pr is double)
                {
                    cena.Add(double.Parse(pr.ToString()));
                }                
            }
            double obshtoCena = 0;
            for (int i = 0; i < ime.Count; i++)
            {
                Console.WriteLine($"{ime[i],-10}{kolichestvo[i],10} {cena[i],25:F2}лв. {(kolichestvo[i] * (double)cena[i]),18}лв.");
                obshtoCena += (kolichestvo[i] * (double)cena[i]);
            }
            Console.WriteLine("-------------------------------------------------------------------------");
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($"Обща стойност на покупките: {obshtoCena}лв.");
            Console.ResetColor();



        }
    }
}
