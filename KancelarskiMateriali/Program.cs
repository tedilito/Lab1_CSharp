using System;

namespace KancelarskiMateriali
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //За нуждите на счетоводиа фирма секретарката трябва да закупи следните
            //консумативи копирна хартия, тонер касети, пакет химикали, пакет маркери,
            //пакет кламери. Тя е редовна клиентка на една книжарница, затова има намаление за нея,
            //което представлява някакъв процент от общата сума. Напишете програма, която изчислява
            //секретарката колко пари ще трябват за да плати сметката, като имате предвид следния ценоразпис:





            double pricePapper = 9.20;
            int countPapper = int.Parse(Console.ReadLine());
            double priceToner = 35.50;
            int countToner = int.Parse(Console.ReadLine());
            double pricePens = 5.35;
            int countPens = int.Parse(Console.ReadLine());
            double priceMarkers = 7.15;
            int countMarkers = int.Parse(Console.ReadLine());
            double priceStapler = 2.85;
            int countStapler = int.Parse(Console.ReadLine());
            int discount = int.Parse(Console.ReadLine());

            double totalPrice = (pricePapper * countPapper) + (priceToner * countToner) + (pricePens * countPens) + (priceMarkers * countMarkers) + (priceStapler * countStapler);
            totalPrice = totalPrice - (totalPrice * discount / 100);

            Console.WriteLine($"Total price: {totalPrice:f2}");

        }
    }
}
