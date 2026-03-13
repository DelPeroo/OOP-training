using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DNS
{
    internal class Iphone : Smartphone
    {
        public Iphone(string brand, string model) : base(brand, model)
        {
        }

        public void FaceID()
        {
            Console.WriteLine($"Сканирование лица для разблокировки, ваш {Model}");
        }
    }
}
