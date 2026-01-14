using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çiftlikproje.Animal
{
    public class Sheep : Animal
    {
        public Sheep(string gender)
        {
            Type = "koyun";
            ProductName = "Yün";
            Gender = gender;
            Age = 1;
            LifeSpan = 100;
            ProductCooldown = 10;
            ProductValue = 30;
            BuyPrice = 70;
            CanSell = false;
            ProductionProgress = 0;
        }
        public override int ProduceAmount()
        {
            return 1;
        }
    }
}