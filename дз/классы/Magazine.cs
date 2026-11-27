using System;

class Magazine
{
    // polya zakrytye, kak v zadanii nuzhno
    private string name;
    private int year;
    private string description;
    private string phone;
    private string email;

    // konstruktor
    public Magazine(string n, int y, string d, string p, string e)
    {
        name = n;
        year = y;
        description = d;
        phone = p;
        email = e;
    }

    // vvod, god perevodim iz stroki v int
    public void Vvod()
    {
        Console.Write("Vvedite nazvanie zhurnala: ");
        name = Console.ReadLine();

        Console.Write("Vvedite god osnovaniya: ");
        year = Convert.ToInt32(Console.ReadLine());

        Console.Write("Vvedite opisanie zhurnala: ");
        description = Console.ReadLine();

        Console.Write("Vvedite kontaktny telefon: ");
        phone = Console.ReadLine();

        Console.Write("Vvedite kontaktny e-mail: ");
        email = Console.ReadLine();
    }

    // vyvod
    public void Vyvod()
    {
        Console.WriteLine("Nazvanie zhurnala: " + name);
        Console.WriteLine("God osnovaniya: " + year);
        Console.WriteLine("Opisanie zhurnala: " + description);
        Console.WriteLine("Telefon redakcii: " + phone);
        Console.WriteLine("E-mail redakcii: " + email);
    }

    // gettery i settery dlya kazhdogo polya
    public string GetName()
    {
        return name;
    }

    public void SetName(string n)
    {
        name = n;
    }

    public int GetYear()
    {
        return year;
    }

    public void SetYear(int y)
    {
        year = y;
    }

    public string GetDescription()
    {
        return description;
    }

    public void SetDescription(string d)
    {
        description = d;
    }

    public string GetPhone()
    {
        return phone;
    }

    public void SetPhone(string p)
    {
        phone = p;
    }

    public string GetEmail()
    {
        return email;
    }

    public void SetEmail(string e)
    {
        email = e;
    }
}
