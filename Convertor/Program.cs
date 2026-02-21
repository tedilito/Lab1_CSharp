using System;

namespace Convertor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Да се сьздале конзолно приложение на С# за Бързо преобразуване от една mерна единица в друга:

            Console.WriteLine("Molq izberete kakvo shte konvertiratate(VUVEDETE CIFRATA NA SUOTVETNIQ IZBOR):" +
                "\n1. milimetur kum metur" +
                "\n2. kilogram kum ton" +
                "\n3. vek kum godina" +
                "\n4. minuti kum chasove" +
                "\n5. Celczii kum farenhait" +
                "\n6. Farenhait kum Kelvin");

            int izbor = int.Parse(Console.ReadLine());

            switch (izbor)
            {
                case 1:
                    MilimeturKumMetur();
                    break;

                case 2:
                    KilogramKumTon();
                    break;

                case 3:
                    VekKumGodina();
                    break;

                case 4:
                    MinutiKumChasove();
                    break;

                case 5:
                    CelcziiKumFarenhait();
                    break;

                case 6:
                    FarenhaitKumKelvin();
                    break;



                default:
                    Console.WriteLine("Greshen izbor");
                    break;
            }




        }

        public static void MilimeturKumMetur()
        {
            Console.WriteLine("Vuvedete kolko milimetra iskate da konvertirate kum metri:");
            double milimetri = double.Parse(Console.ReadLine());
            double metri = milimetri / 1000;
            Console.WriteLine($"{milimetri} milimetra sa ravni na {metri} metra.");
        }

        public static void KilogramKumTon()
        {
            Console.WriteLine("Vuvedete kolko kilogram iskate da konvertirate kum tonove:");
            double kilogrami = double.Parse(Console.ReadLine());
            double toni = kilogrami / 1000;
            Console.WriteLine($"{kilogrami} kilograma sa ravni na {toni:F2} tona.");
        }

        public static void VekKumGodina()
        {
            Console.WriteLine("Vuvedete kolko vek iskate da konvertirate kum godina:");
            double vekove = double.Parse(Console.ReadLine());
            double godini = vekove * 100;
            Console.WriteLine($"{vekove} veka sa ravni na {godini:F2} godina.");
        }

        public static void MinutiKumChasove()
        {
            Console.WriteLine("Vuvedete kolko minuti iskate da konvertirate kum chasove:");
            double minuti = double.Parse(Console.ReadLine());
            double chasove = minuti / 60;
            Console.WriteLine($"{minuti} minuti sa ravni na {chasove} chasove.");
        }

        public static void CelcziiKumFarenhait()
        {
            Console.WriteLine("Vuvedete kolko Celczii iskate da konvertirate kum Farenhait:");
            double celczii = double.Parse(Console.ReadLine());
            double farenhait = (celczii * 9 / 5) + 32;
            Console.WriteLine($"{celczii} Celczii sa ravni na {farenhait:F2} Farenhait.");
        }

        public static void FarenhaitKumKelvin()
        {
            Console.WriteLine("Vuvedete kolko Farenhait iskate da konvertirate kum Kelvin:");
            double farenhait = double.Parse(Console.ReadLine());
            double kelvin = (farenhait - 32) * 5 / 9 + 273.15;
            Console.WriteLine($"{farenhait} Farenhait sa ravni na {kelvin:F2} Kelvin.");

        }



    }
}
