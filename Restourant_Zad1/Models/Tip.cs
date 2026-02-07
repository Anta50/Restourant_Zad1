using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restourant_Zad1.Models
{
    internal class Tip
    {
        double amount;
        double percent;
        public double Amount
        { get { return amount; } 
          set { amount = value; } 
        }

        public double Percent
            { get { return percent; } 
            set { if (value > 1)
                    percent = value / 100.0;
              else
                    percent = value; } 
        }

        public Tip(double amount, double percent) 
        {
            Amount = amount;
            Percent = percent;
            
        }
        public double CalculateTip()
        { return Amount * Percent; }

        public double CalculateTotal()
        { return CalculateTip() + this.Amount; }
    }
}
