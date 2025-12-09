using System;
using System.Collections.Generic;
using System.Text;

namespace domaca_uloha
{

    internal class FileEngine:pridanieKontaktu
    {
        PridanieOperacie pridanieOperacie = new PridanieOperacie();


        
        Ukladanie_kontaktu ukladanie_Kontaktu = new Ukladanie_kontaktu();
        Extractfromfile extractfromfile = new Extractfromfile();
        
        public void FileEngineStart(pridanieKontaktu pridanie_Kontaktu)
        {
           
            Console.WriteLine("vyber ktoru operaciu chces pouzit");
            Console.WriteLine(" 1: PRIDAJ KONTAKT\n 2: UKAZ VSETKY ULOZENE KONTAKTY\n 3: ABECEDNY ZOZNAM KONTAKTOV");
            int operacia = int.Parse(Console.ReadLine());

            switch (operacia)
            {
                case 1:
                    pridanieOperacie.PridanieKontaktu(pridanie_Kontaktu);
                   
                    break;
                case 2:
                    extractfromfile.ExtractContact(pridanie_Kontaktu);
                   
                    break;
                    
                case 3:
                    Console.WriteLine("Tato Operacia este nebola pridana prosim skus to po update");
                    break;

            }
        }
    }
}







