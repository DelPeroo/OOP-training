
using System;
namespace DNS
{

    class Program
    {
        static void Main(string[] args)
        {
            Iphone pro15 = new Iphone("Apple", "15 pro");
            pro15.TurnOn();
            pro15.FaceID();
            Console.WriteLine($"Введите скидку для смартфона {pro15.Brand} {pro15.Model}:");
            string input = Console.ReadLine();
            int a = int.Parse(input);
            double finalPrice = pro15.GetPriceWithDiscount(a);
            Console.WriteLine($"Итоговая цена: {finalPrice} руб.");
        }
    }
}