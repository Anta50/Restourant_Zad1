using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restourant_Zad1.Views
{
    internal class Display
    {
        public double Amount { get; set; }
        public double Percent { get; set; }
        public double Total { get; set; }
        public double TipAmount { get; set; }

        public void GetValues()
        {
            Console.Write("Amount-> ");
            this.Amount=double.Parse(Console.ReadLine());
            Console.Write("Percent-> ");
            this.Percent=double.Parse(Console.ReadLine());
        }

        public void ShowAll()
        {
            Console.WriteLine($"Total bill: {this.Total}");
            Console.WriteLine($"TipAmount: {this.TipAmount}");
        }

        public Display()
        {
            this.Amount = 0;
            this.Percent = 0;
            this.TipAmount = 0;
            this.Total = 0;
            GetValues();
        }

    }
}
