using System;
using System.Collections.Generic;
using System.Text;

namespace domaca_uloha
{
    internal class PridanieOperacie
    {
        pridanieKontaktu pridanie_Kontaktu = new pridanieKontaktu();
        Ukladanie_kontaktu ukladanie_Kontaktu = new Ukladanie_kontaktu();
        Extractfromfile extractfromfile = new Extractfromfile();

        public void PridanieKontaktu()

        {

            Console.WriteLine("zadaj path k suboru");

            pridanie_Kontaktu.path = Console.ReadLine();
            Console.WriteLine("zadaj meno");
            pridanie_Kontaktu.name = Console.ReadLine();
            Console.WriteLine("zadaj priezvisko");
            pridanie_Kontaktu.surname = Console.ReadLine();
            Console.WriteLine("zadaj adresu");
            pridanie_Kontaktu.adess = Console.ReadLine();
            Console.WriteLine("zadaj mail:");
            pridanie_Kontaktu.mail = Console.ReadLine();
            int cislo = 0;
            bool spravne = false;

            while (!spravne)
            {
                Console.WriteLine("zadaj telefonne cislo:");
                string input = Console.ReadLine();

                try
                {
                    cislo = Convert.ToInt32(input);
                    spravne = true;
                }
                catch
                {
                    Console.WriteLine("Zadal si nespravne cislo, skus znova.");
                }
            }

            pridanie_Kontaktu.phone_number = cislo;



            ukladanie_Kontaktu.UlozKontaktDoFile(pridanie_Kontaktu);
            extractfromfile.ExtractContact(pridanie_Kontaktu);
        }
    }
}
