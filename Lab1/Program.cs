using System;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.5 Да се сьздаде конзолно приложение на С# за намиране лицата на следните
            // фигури: квадрат, правоъгълник, крыг, успоредник, трапец, лице на триъгълник
            //по 3 страни.Входните данни се въвеждат от потребителят



            Console.WriteLine("Izberete figura za namirane na liceto i:");
            Console.WriteLine("Vuzmojnite figuri sa: kvadrat, pravoagalnik, krug, usporednik, trapec, triugulnik");
            string userChoice = Console.ReadLine();
            while (userChoice != "exit")
            {
                switch (userChoice)
                {

                    case "kvadrat":
                        Console.WriteLine("Vavedete strana A:");
                        double stranaA = double.Parse(Console.ReadLine());

                        Console.WriteLine($"Liceto na kvadrata e: {CalculateLiceKvadrat(stranaA):f2}");
                        break;

                    case "pravoagalnik":
                        Console.WriteLine("Vavedete strana A:");
                        stranaA = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete strana B:");
                        double stranaB = double.Parse(Console.ReadLine());

                        Console.WriteLine($"Liceto na pravoagalnika e: {CalculateLicePravoagalnik(stranaA, stranaB):f2}");
                        break;

                    case "krug":
                        Console.WriteLine("Vavedete radius R:");
                        double radiusR = double.Parse(Console.ReadLine());



                        Console.WriteLine($"Liceto na kruga e: {CalculateLiceKrug(radiusR):f2}");
                        break;

                    case "usporednik":
                        Console.WriteLine("Vavedete strana A:");
                        stranaA = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete visochina H:");
                        double visochinaH = double.Parse(Console.ReadLine());



                        Console.WriteLine($"Liceto na usporednika e: {CalculateLiceUsporednik(stranaA, visochinaH):f2}");
                        break;

                    case "trapec":
                        Console.WriteLine("Vavedete strana A:");
                        stranaA = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete strana B:");
                        stranaB = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete visochina H:");
                        visochinaH = double.Parse(Console.ReadLine());



                        Console.WriteLine($"Liceto na trapeca e: {CalculateLiceTrapec(stranaA, stranaB, visochinaH):f2}");
                        break;

                    case "triugulnik":
                        Console.WriteLine("Vavedete strana A:");
                        stranaA = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete strana B:");
                        stranaB = double.Parse(Console.ReadLine());
                        Console.WriteLine("Vavedete strana C:");
                        double stranaC = double.Parse(Console.ReadLine());



                        Console.WriteLine($"Liceto na triugulnika po tri strani e: {CalculateLiceTriugulnikPoTriStrani(stranaA, stranaB, stranaC):f2}");
                        break;

                    default:
                        Console.WriteLine("Nevaliden izbor");
                        break;
                }

                Console.WriteLine("Izberete figura za namirane na liceto i:");
                userChoice = Console.ReadLine();
            }








        }
        public static double CalculateLiceKvadrat(double stranaA)
        {
            return stranaA * stranaA;
        }

        public static double CalculateLicePravoagalnik(double stranaA, double stranaB)
        {
            return stranaA * stranaB;
        }

        public static double CalculateLiceKrug(double radiusR)
        {
            return Math.PI * Math.Pow(radiusR, 2);
        }

        public static double CalculateLiceUsporednik(double stranaA, double visochinaH)
        {
            return stranaA * visochinaH;
        }

        public static double CalculateLiceTrapec(double stranaA, double stranaB, double visochinaH)
        {
            return ((stranaA + stranaB) / 2) * visochinaH;
        }

        public static double CalculateLiceTriugulnikPoTriStrani(double stranaA, double stranaB, double stranaC)
        {
            double poluperimetar = (stranaA + stranaB + stranaC) / 2;
            return Math.Sqrt(poluperimetar * (poluperimetar - stranaA) *
                (poluperimetar - stranaB) * (poluperimetar - stranaC));




        }





    }
}

