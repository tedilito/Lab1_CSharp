using System;

namespace PrintiraneNaVizitka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Дадена фирма има име, адрес, телефонен номер, факс номер, уеб сайт и
            // мениджър.Мениджърът има име, фамилия и телефонен номер. Напишете
            // програма, която чете информацията за фирмата и нейния менилжър ия
            //отпечатва след това на конзолата


            string companyName = Console.ReadLine();
            string companyAddress = Console.ReadLine();
            string phoneNumber = Console.ReadLine();
            string faxNumber = Console.ReadLine();
            string website = Console.ReadLine();

            string managerFirstName = Console.ReadLine();
            string managerLastName = Console.ReadLine();
            string managerPhone = Console.ReadLine();

            Console.WriteLine(companyName);
            Console.WriteLine("Address: " + companyAddress);
            Console.WriteLine("Tel. " + phoneNumber);

            if (faxNumber == "")
            {
                Console.WriteLine("Fax: (no fax)");
            }
            else
            {
                Console.WriteLine("Fax: " + faxNumber);
            }

            Console.WriteLine("Web site: " + website);
            Console.WriteLine("Manager: " + managerFirstName + " " + managerLastName + " (tel. " + managerPhone + ")");
        }
    }
}
