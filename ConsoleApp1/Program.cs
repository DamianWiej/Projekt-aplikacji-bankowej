Karta_Kredytowa karta1 = new Karta_Kredytowa("Jan Kowalski", 1200);
karta1.Dokonaj_Płatności(-600); //nieprawidłowa kwota
karta1.Dokonaj_Płatności(1000);
karta1.Dokonaj_Płatności(500); //przekracza limit kredytowy
karta1.Sprawdź_Limit_Kredytowy();
karta1.Spłać_Zadłużenie(600);
karta1.Sprawdź_Limit_Kredytowy();
karta1.Dokonaj_Płatności(500);
karta1.Dokonaj_Płatności(100); //przekracza limit operacji
karta1.Resetuj_Operacje();
karta1.Dokonaj_Płatności(100);





class Karta_Kredytowa
{
    private string Właściciel;
    private string Numer_Karty;
    private int Zadłużenie;
    private int Limit_Kredytowy;
    private int Operacje_Na_Dzień;
    private int Wykonane_Operacje;

    public Karta_Kredytowa(string Właściciel, int Limit_Kredytowy)
    {
        this.Właściciel = Właściciel;
        this.Numer_Karty = Generacja_Numeru_Karty();
        this.Limit_Kredytowy = Limit_Kredytowy;
        this.Zadłużenie = 0;
        this.Operacje_Na_Dzień = 116;
        this.Wykonane_Operacje = 0;
    }
    
    private string Generacja_Numeru_Karty()
    {
        Random random = new Random();
        string numer = "";
        for (int i = 0; i < 16; i++)
        {
            numer += random.Next(0, 10).ToString();
        }
        return numer;
    }
    private bool Limit_Operacji()
    {
        if (Wykonane_Operacje >= Operacje_Na_Dzień)
        {
            Console.WriteLine("Przekroczono limit operacji na dzień.");
            return false;
        }
        return true;
    }
    public void Dokonaj_Płatności(int kwota)
    {
        if (!Limit_Operacji())
        {
            return;
        }
        if (kwota <= 0)
        {
            Console.WriteLine("Kwota musi być większa od zera.");
            return;
        }
        if (kwota > Limit_Kredytowy - Zadłużenie)
        {
            Console.WriteLine("Przekroczono limit kredytowy.");
            return;
        }
        
        Zadłużenie += kwota;
        Wykonane_Operacje++;
        Console.WriteLine($"Operacja wykonana. Aktualne zadłużenie: {Zadłużenie}");
    }
    public void Spłać_Zadłużenie(int kwota)
    {
        if (!Limit_Operacji())
        {
            return;
        }
        if (kwota <= 0)
        {
            Console.WriteLine("Kwota musi być większa od zera.");
            return;
        }
        if (kwota > Zadłużenie)
        {
            Console.WriteLine("Kwota spłaty przekracza aktualne zadłużenie.");
            return;
        }
        
        Zadłużenie -= kwota;
        Wykonane_Operacje++;
        Console.WriteLine($"Spłata dokonana. Aktualne zadłużenie: {Zadłużenie}");
    }
    public void Sprawdź_Limit_Kredytowy()
    {
        Console.WriteLine($"Limit kredytowy: {Limit_Kredytowy - Zadłużenie}");
    }
    public void Resetuj_Operacje()
    {
        Wykonane_Operacje = 0;
        Console.WriteLine("Limity operacji zostały zresetowane.");
    }

}
