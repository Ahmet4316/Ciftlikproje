using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çiftlikproje.Animal
{
    public class Chicken : Animal
    {
        public Chicken(string gender)
        {
            Type = "Tavuk";
            ProductName = "Yumurta";
            Gender = gender;
            Age = 1;
            LifeSpan = 80;
            ProductCooldown = 5;
            ProductValue = 15;
            CanSell = false;
            ProductionProgress = 0;
            BuyPrice = 30;
        }
        public override int ProduceAmount()
        {
            return 1;
        }
    }

}
