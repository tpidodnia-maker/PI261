using System;

class Program
{
    static void Main()
    {
        // 1. Veb-sait
        Console.WriteLine("=== Veb-sait (Website) ===");
        Website site = new Website("", "", "", "");
        site.Vvod();
        site.Vyvod();
        Console.WriteLine("GetName(): " + site.GetName());
        site.SetName("Novoe nazvanie saita");
        Console.WriteLine("Posle SetName: " + site.GetName());
        Console.WriteLine();

        // 2. Zhurnal
        Console.WriteLine("=== Zhurnal (Magazine) ===");
        Magazine mag = new Magazine("", 0, "", "", "");
        mag.Vvod();
        mag.Vyvod();
        Console.WriteLine("GetYear(): " + mag.GetYear());
        mag.SetYear(2025);
        Console.WriteLine("Posle SetYear: " + mag.GetYear());
        Console.WriteLine();

        // 3. Magazin
        Console.WriteLine("=== Magazin (Shop) ===");
        Shop shop = new Shop("", "", "", "", "");
        shop.Vvod();
        shop.Vyvod();
        Console.WriteLine("GetAddress(): " + shop.GetAddress());
        shop.SetAddress("Novy adres");
        Console.WriteLine("Posle SetAddress: " + shop.GetAddress());
    }
}
