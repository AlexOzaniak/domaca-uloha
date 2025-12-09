using domaca_uloha;
pridanieKontaktu pridanieKontaktu = new pridanieKontaktu();
FileEngine engine = new FileEngine();
Console.WriteLine("zadaj path k suboru");

pridanieKontaktu.path = Console.ReadLine();
while (true)
{
    
    
    
   
    engine.FileEngineStart(pridanieKontaktu);

}
