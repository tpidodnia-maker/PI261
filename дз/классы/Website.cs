using System;

class Website
{
    // vse polya zakrytye, chtoby k nim ne lyali izvne
    private string name;
    private string url;
    private string description;
    private string ip;

    // konstruktor zapolnyaet polya pri sozdanii obekta
    public Website(string n, string u, string d, string i)
    {
        name = n;
        url = u;
        description = d;
        ip = i;
    }

    // vvod dannyh s klaviaturi
    public void Vvod()
    {
        Console.Write("Vvedite nazvanie saita: ");
        name = Console.ReadLine();

        Console.Write("Vvedite put k saitu (URL): ");
        url = Console.ReadLine();

        Console.Write("Vvedite opisanie saita: ");
        description = Console.ReadLine();

        Console.Write("Vvedite IP adres saita: ");
        ip = Console.ReadLine();
    }

    // vyvod vseh poley na ekran
    public void Vyvod()
    {
        Console.WriteLine("Nazvanie saita: " + name);
        Console.WriteLine("Put k saitu: " + url);
        Console.WriteLine("Opisanie saita: " + description);
        Console.WriteLine("IP adres saita: " + ip);
    }

    // gettery
    public string GetName()
    {
        return name;
    }

    public string GetUrl()
    {
        return url;
    }

    public string GetDescription()
    {
        return description;
    }

    public string GetIp()
    {
        return ip;
    }

    // settery
    public void SetName(string n)
    {
        name = n;
    }

    public void SetUrl(string u)
    {
        url = u;
    }

    public void SetDescription(string d)
    {
        description = d;
    }

    public void SetIp(string i)
    {
        ip = i;
    }
}
