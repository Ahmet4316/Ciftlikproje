using Çiftlikproje.Animal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Çiftlikproje.Animal
{
    public partial class Form1 : Form
    {
        List<Animal> animals = new List<Animal>();
        List<ProductStock> stock = new List<ProductStock>();
        Timer productionTimer = new Timer();
        Timer lifeTimer = new Timer();
        Animal currentProducing = null;
        decimal cash = 200;
        Dictionary<string, int> productPrices = new Dictionary<string, int>()
        {
        { "Süt", 30 },
        { "Yumurta", 5 },
        { "Yün", 20 }
        };

        public Form1()
        {
            InitializeComponent();
            InitializeApp();
        }
        private void InitializeApp()
        {
            cmbType.Items.AddRange(new string[] { "İnek", "Tavuk", "Koyun" });
            cmbgender.Items.AddRange(new string[] { "Dişi", "Erkek" });
            cmbType.SelectedIndex = 0;
            cmbgender.SelectedIndex = 0;

            Hayvanlar.SelectedIndexChanged += Hayvanlar_SelectedIndexChanged;
            btnAddAnimal.Click += BtnAddAnimal_Click;

            productionTimer.Interval = 1000;
            productionTimer.Tick += ProductionTimer_Tick;

            lifeTimer.Interval = 1000;
            lifeTimer.Tick += LifeTimer_Tick;
            lifeTimer.Start();
            UpdateStockList();
            UpdateCashlabel();
        }
        private void BtnAddAnimal_Click(object sender, EventArgs e)
        {
            int qty = (int)nudCount.Value;
            string type = cmbType.SelectedItem.ToString().ToLower();
            string gender = cmbgender.SelectedItem.ToString();

            int unitPrice = 0;

            if (type == "inek") unitPrice = 100;
            else if (type == "tavuk") unitPrice = 30;
            else unitPrice = 80;

            int totalCost = unitPrice * qty;

            if (cash < totalCost)
            {
                MessageBox.Show($"Yetersiz bakiye Gerekli: {totalCost} TL");
                return;
            }

            cash -= totalCost;
            lblcash.Text = $"Kasa: {cash} TL";

            for (int i = 0; i < qty; i++)
            {
                Animal newAnimal;

                if (type == "inek")
                    newAnimal = new Cow(gender);
                else if (type == "tavuk")
                    newAnimal = new Chicken(gender);
                else
                    newAnimal = new Sheep(gender);

                animals.Add(newAnimal);

                StartAutoProductionFor(newAnimal);

            }
            UpdateAnimalList();

        }
        private void UpdateAnimalList()
        {
            int oldIndex = Hayvanlar.SelectedIndex;
            Hayvanlar.Items.Clear();
            foreach (var a in animals)
                Hayvanlar.Items.Add(a.ToString());
            if (oldIndex >= 0 && oldIndex < Hayvanlar.Items.Count)
                Hayvanlar.SelectedIndex = oldIndex;
        }
        private void Hayvanlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Hayvanlar.SelectedIndex < 0)
            {
                txtAnimalsInfo.Text = "Hayvan bilgisi burada gösterilecek.";
                progressBar1.Value = 0;
                return;
            }
            var a = animals[Hayvanlar.SelectedIndex];
            bool producible = a.CanProduce();
            txtAnimalsInfo.Text =
                $"Tür: {a.Type}\r\n" +
                $"Yaş: {a.Age}\r\n" +
                $"Yaşam Süresi: {a.LifeSpan}\r\n" +
                $"Ürün: {a.ProductName}\r\n" +
                $"Üretim süresi: {a.ProductCooldown}\r\n" +
                $"Üretebilir mi: {(producible ? "Evet" : "Hayır")}\r\n" +
                $"İlerleme: {a.ProductionProgress}/{a.ProductCooldown}";
            progressBar1.Maximum = a.ProductCooldown > 0 ? a.ProductCooldown : 1;
            if (a.ProductionProgress > progressBar1.Maximum)
                progressBar1.Maximum = a.ProductionProgress;

            progressBar1.Value = a.ProductionProgress <= progressBar1.Maximum
                ? a.ProductionProgress : progressBar1.Maximum;
        }
        private void ProductionTimer_Tick(object sender, EventArgs e)
        {
            foreach (var a in animals.ToList())
            {
                if (!a.CanProduce()) continue;

                a.ProductionProgress++;

                if (a.ProductionProgress >= a.ProductCooldown)
                {
                    int amount = a.ProduceAmount();
                    AddToStock(a.ProductName, amount);
                    a.ProductionProgress = 0;
                    a.CanSell = false;
                } }
            UpdateStockList();
            UpdateAnimalList();}
        private void LifeTimer_Tick(object sender, EventArgs e)
        {
            bool removed = false;
            foreach (var a in animals.ToArray())
            {
                a.LifeSpan--;

                if (a.LifeSpan <= 0)
                {
                    animals.Remove(a);
                    removed = true;
                }
            }

            if (removed)
            {
                UpdateAnimalList();
                Hayvanlar_SelectedIndexChanged(null, null);
            }
        }
        private void AddToStock(string name, int amount)
        {
            ProductStock found = null;

            foreach (var s in stock)
            {
                if (s.Name == name)
                {
                    found = s;
                    break;
                }
            }
            if (found == null)
            {
                int price = GetPriceForProduct(name);
                stock.Add(new ProductStock
                {
                    Name = name,
                    Quantity = amount,
                    Price = price
                });
            }
            else
            {
                found.Quantity += amount;
            }

            UpdateStockList();
        }
        private int GetPriceForProduct(string name)
        {
            switch (name)
            {
                case "Süt": return 50;
                case "Yumurta": return 15;
                case "Yün": return 30;
            }
            return 10;
        }
        private void UpdateStockList()
        {
            Sepet.Items.Clear();
            foreach (var item in stock)
                Sepet.Items.Add($"{item.Name} (x{item.Quantity})");
        }
        private void UpdateCashlabel()
        {
            lblcash.Text = $"Kasa: {cash} TL";
        }
        private void StartAutoProductionFor(Animal a)
        { 
            if (a.CanProduce() && a.ProductCooldown > 0)
            {
                a.ProductionProgress = 0;

                if (!productionTimer.Enabled)
                    productionTimer.Start();
            }
        }

         private void btnSellAll_Click_1(object sender, EventArgs e)
        {

            if (stock.Count == 0)
            {
                MessageBox.Show("Satılacak ürün yok!");
                return;
            }

            int totalEarned = 0;

            foreach (var item in stock)
            {
                if (item.Quantity > 0 && productPrices.ContainsKey(item.Name))
                {
                    int price = productPrices[item.Name];
                    totalEarned += item.Quantity * price;
                }
            }

            cash += totalEarned;
            lblcash.Text = $"Kasa: {cash} TL";
            foreach (var item in stock)
                item.Quantity = 0;
            UpdateStockList();

            MessageBox.Show($"{totalEarned} TL kazandınız");
        }

    
        }
    }

