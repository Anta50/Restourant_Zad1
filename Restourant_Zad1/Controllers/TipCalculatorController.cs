using Restourant_Zad1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restourant_Zad1.Models;

namespace Restourant_Zad1.Controllers
{
    internal class TipCalculatorController
    {
        Display display;
        Tip tip;
        public TipCalculatorController()
        {
            display = new Display();
            tip=new Tip(display.Amount,display.Percent);
            display.Total = tip.CalculateTotal();
            display.TipAmount = tip.CalculateTip();
            display.ShowAll();
        }
    }
}
