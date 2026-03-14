int whileCis = 0;

while (whileCis == 0)
{
    Console.WriteLine("Zadejte na číselné stupnici (0-15) požadovanou akci.");
    Console.WriteLine("Stiskněte:");
    Console.WriteLine("0 pro ukončení");
    Console.WriteLine("1 pro správu uživatelů");
    Console.WriteLine("2 pro změnu operátora");
    Console.WriteLine("Zbytek bude doplněn.");
    
    Console.Write("Zadejte:");
    string menu = Console.ReadLine();
    Console.WriteLine("");

    if (menu == "0")
    {
        whileCis++;
        Console.WriteLine("Aplikace bude ukončena.");
    }
    
    else if (menu == "1")
    {
        Console.WriteLine("Akce nelze provést. Očekáváme v X/Ytém milníku, zítra polojasno, v Praze a severních Čechách oblačno, na horách a ve Slezku přeháňky.");
    }
    else if (menu == "2")
    {
        Console.WriteLine("Todle neni Vodafone.");
    }
    else if (menu == "3" || menu == "4" || menu == "5" || menu == "6" || menu == "7" || menu == "8" || menu == "9" || menu == "10" || menu == "11" || menu == "12" || menu == "13" || menu == "14" || menu == "15")
    {
        Console.WriteLine("Bude doplněno.");
    }
    else {
        Console.WriteLine("Opakujte vstup.");
    }

    Console.WriteLine("------------------------------ Filip Turek na tři: _l_");
}