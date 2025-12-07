
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace domaca_uloha
{
    internal class Extractfromfile
    {
        List<string> kontakty = new List<string>();


        public void ExtractContact(pridanieKontaktu kontakt)
        {
            

            foreach (string line in File.ReadLines(kontakt.path))
            {
                string[] parts = line.Split(';');
               string ulozeneMeno = kontakt.name = parts[0];
            string ulozenePriezvisko =   kontakt.surname = parts[1];
            string ulozenaAdresa =   kontakt.adess = parts[2];
                string UlozenyMail = kontakt.mail = parts[3];
              int ulozeneCislo =   kontakt.phone_number = int.Parse(parts[4]);
                Console.WriteLine($"meno: {ulozeneMeno} Priezvisko: {ulozenePriezvisko} Adresa: {ulozenaAdresa} Mail: {UlozenyMail} Cislo: {ulozeneCislo}");
                
                

            }
            
            
        }
        
    }
}
