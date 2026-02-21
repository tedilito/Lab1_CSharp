using System;

namespace BasketbolnoOburudvane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ива решава, че иска да се занимава с баскетбол, но за да тренира е нужна
            //екипировка.Напишете програма, която изчислява какви разходи ще има Ива,
            // ако започне да тренира, като знаете колко е таксата за тренировки по баскетбол
            // за период от 1 година


            double priceBasketball = double.Parse(Console.ReadLine());

            double priceShoes = priceBasketball - (priceBasketball * 0.4);

            double priceOutfit = priceShoes - (priceShoes * 0.2);

            double priceBall = priceOutfit / 4;

            double priceAccessories = priceBall / 5;

            double totalPrice = priceBasketball + priceShoes + priceOutfit + priceBall + priceAccessories;

            Console.WriteLine(totalPrice);
        }
    }
}
