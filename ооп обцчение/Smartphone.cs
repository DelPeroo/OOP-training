using System;
using System.Collections.Generic;
using System.Text;

namespace DNS
{
    internal class Smartphone
    {
        public string Brand;
        public string Model;

        public Smartphone(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }
        private double _price = 1000;
        public void TurnOn()
        {
            Console.WriteLine($"Телефон {Brand} {Model} включился");
        }

        public double GetPriceWithDiscount(int percent)
        {
            double discountAmount = _price * percent / 100;
            return _price - discountAmount;
        }
    }
}
