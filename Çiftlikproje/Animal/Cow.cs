using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çiftlikproje.Animal
{
    public class Cow : Animal
    {
        public Cow(string gender)
        {
            Type = "İnek";
            ProductName = "Süt";
            Gender = gender;
            Age = 1;
            LifeSpan = 120;
            ProductCooldown = 8;
            ProductValue = 50;
            CanSell = false;
            ProductionProgress = 0;
            BuyPrice = 100;
        }
        public override int ProduceAmount()
        {
            return 1;
        }
    }
}
