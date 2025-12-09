using System;
using System.Collections.Generic;
using System.Text;

namespace domaca_uloha
{
    internal class PridanieOperacie
    {
        
        Ukladanie_kontaktu ukladanie_Kontaktu = new Ukladanie_kontaktu();
        Extractfromfile extractfromfile = new Extractfromfile();

        public void PridanieKontaktu(pridanieKontaktu kontaktu)

        {

            Console.WriteLine("zadaj meno");
            kontaktu.name = Console.ReadLine();
            Console.WriteLine("zadaj priezvisko");
          kontaktu.surname = Console.ReadLine();
            Console.WriteLine("zadaj adresu");
            kontaktu.adess = Console.ReadLine();
            Console.WriteLine("zadaj mail:");
            kontaktu.mail = Console.ReadLine();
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

            kontaktu.phone_number = cislo;



            ukladanie_Kontaktu.UlozKontaktDoFile(kontaktu);
            extractfromfile.ExtractContact( kontaktu);
        }
    }
}
