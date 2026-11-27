using System;

class Shop
{
    // vse 5 poley, vse private
    private string name;
    private string address;
    private string profile;
    private string phone;
    private string mail;

    // konstruktor
    public Shop(string n, string a, string pr, string p, string m)
    {
        name = n;
        address = a;
        profile = pr;
        phone = p;
        mail = m;
    }

    // vvod dannyh o magazine
    public void Vvod()
    {
        Console.Write("Vvedite nazvanie magazina: ");
        name = Console.ReadLine();

        Console.Write("Vvedite adres magazina: ");
        address = Console.ReadLine();

        Console.Write("Vvedite profil magazina: ");
        profile = Console.ReadLine();

        Console.Write("Vvedite kontaktny telefon: ");
        phone = Console.ReadLine();

        Console.Write("Vvedite kontaktny e-mail: ");
        mail = Console.ReadLine();
    }

    // vyvod s podpisyami, chtoby bilo poniatno
    public void Vyvod()
    {
        Console.WriteLine("Nazvanie magazina: " + name);
        Console.WriteLine("Adres: " + address);
        Console.WriteLine("Profil magazina: " + profile);
        Console.WriteLine("Telefon: " + phone);
        Console.WriteLine("E-mail: " + mail);
    }

    // gettery
    public string GetName()
    {
        return name;
    }

    public string GetAddress()
    {
        return address;
    }

    public string GetProfile()
    {
        return profile;
    }

    public string GetPhone()
    {
        return phone;
    }

    public string GetMail()
    {
        return mail;
    }

    // settery
    public void SetName(string n)
    {
        name = n;
    }

    public void SetAddress(string a)
    {
        address = a;
    }

    public void SetProfile(string pr)
    {
        profile = pr;
    }

    public void SetPhone(string p)
    {
        phone = p;
    }

    public void SetMail(string m)
    {
        mail = m;
    }
}
