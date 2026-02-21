using System;

namespace SredenRazhodNaAvtomobil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Да се създаде конзолно приложение на С# за намиране средния разход на автомобил. Входните данни са: обем на резервоара и модел на автомобила. Изходните данни са: среден разход за 100км и модел на автомобила.

            double obemRezervoar = double.Parse(Console.ReadLine());
            string carModel = Console.ReadLine();

            double razhodNa100km = obemRezervoar / 100 * 100;

            Console.WriteLine($"Vashiqt sreden razhod za 100km e {razhodNa100km} vse pak e {carModel}");

        }
    }
}
