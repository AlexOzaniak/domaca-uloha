using System;
using System.Collections.Generic;
using System.Text;

namespace domaca_uloha
{

    internal class FileEngine
    {
        PridanieOperacie PridanieOperacie = new PridanieOperacie();


        pridanieKontaktu pridanie_Kontaktu = new pridanieKontaktu();
        Ukladanie_kontaktu ukladanie_Kontaktu = new Ukladanie_kontaktu();
        Extractfromfile extractfromfile = new Extractfromfile();
        VypisKontaktov vypisKontaktov = new VypisKontaktov();
        public void FileEngineStart()
        {

            Console.WriteLine("zadaj path k suboru");

            pridanie_Kontaktu.path = Console.ReadLine();





            Console.WriteLine("vyber ktoru operaciu chces pouzit");
            Console.WriteLine("operacia c1: PRIDAJ KONTAKT\n 2: UKAZ VSETKY ULOZENE KONTAKTY\n 3: ABECEDNY ZOZNAM KONTAKTOV");
            int operacia = int.Parse(Console.ReadLine());

            switch (operacia)
            {
                case 1:
                    PridanieOperacie.PridanieKontaktu();
                    break;
                case 2:
                    extractfromfile.ExtractContact(pridanie_Kontaktu);
                    break;

            }
        }
    }
}







