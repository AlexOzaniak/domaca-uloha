using System;
using System.Collections.Generic;
using System.Text;

namespace domaca_uloha
{
    internal class Ukladanie_kontaktu
    {
        

        public void UlozKontaktDoFile(pridanieKontaktu kontakt)
        {
           string path = kontakt.path;
            string meno = kontakt.name;
            string priezvisko = kontakt.surname;
            string adresa = kontakt.adess;
            string mail = kontakt.mail;
            int phone_number = kontakt.phone_number;
            using (StreamWriter file = new StreamWriter(path, true)) // na toto osm pozeral ytb tutorial budem to potrebovat aj do polrocneho projektu
            {
                file.WriteLine($"{meno};{priezvisko};{adresa}; {mail}; {phone_number}");

                
               

            }
            



        }

    }
}
