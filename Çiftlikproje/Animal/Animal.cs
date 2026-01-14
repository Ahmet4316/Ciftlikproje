using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çiftlikproje.Animal
{
    public abstract class Animal
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Type { get; set; }
        public string ProductName { get; set; }
        public string Gender { get; set; } = "Erkek";
        public int Age { get; set; }
        public int LifeSpan { get; set; }
        public int ProductValue { get; set; }
        public int ProductCooldown { get; set; }
        public bool CanSell { get; set; }
        public int ProductionProgress { get; set; }
        public int BuyPrice { get; set; }

        public Animal()
        {
            Age = 0;
            ProductionProgress = 0;
            CanSell = false;
        }
        public bool CanProduce()
        {
            if (Type == "Tavuk" || Type == "İnek")
                return Gender == "Dişi";
            if (Type == "koyun")
                return true;

            return false;
        }
        public abstract int ProduceAmount();

        public override string ToString()
        {
            return $"{Type} | Yaş: {Age} | Ömür: {LifeSpan}";
        }
    }
}
