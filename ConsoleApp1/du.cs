using System;
using Microsoft.Data.Sqlite;

int whileCis = 0;
int SpravaUzivateluCis = 0;
int upravaInfoUzivateleCis = 0;
int spravaKnihCis = 0;

// Připojení a vytvoření souboru s pomocí od AI (já navrhl strukturu, řešil, kam patří "NOT NULL", názvy, jednotlivé tabulky, proměnné a korekci, zda to dává smysl)
using var connection = new SqliteConnection("Data Source=knihovna.db");
connection.Open();

var createCmd = connection.CreateCommand();
createCmd.CommandText = @"
    CREATE TABLE IF NOT EXISTS Seznam_Knih (
        Kniha_ID INTEGER PRIMARY KEY AUTOINCREMENT,
        Nazev TEXT NOT NULL,
        Autor TEXT NOT NULL,
        ISBN TEXT, 
        Rok_Vydani INTEGER NOT NULL,
        Kategorie TEXT NOT NULL
    );

    CREATE TABLE IF NOT EXISTS Seznam_Kusu (
        Kus_ID INTEGER PRIMARY KEY AUTOINCREMENT,
        Kniha_ID_SK INTEGER NOT NULL, 
        Uvolnen TEXT NOT NULL DEFAULT 'Ano',
        FOREIGN KEY (Kniha_ID_SK) REFERENCES Seznam_Knih(Kniha_ID)
    );

    CREATE TABLE IF NOT EXISTS Seznam_Ctenaru (
        Ctenar_ID INTEGER PRIMARY KEY AUTOINCREMENT,
        Jmeno TEXT NOT NULL,
        Prijmeni TEXT NOT NULL,
        Datum_Registrace TEXT NOT NULL,
        Kontakt_Tel TEXT NOT NULL,
        Kontakt_Email TEXT NOT NULL
    );

    CREATE TABLE IF NOT EXISTS Kniha_Knih (
        Vypujcka_ID INTEGER PRIMARY KEY AUTOINCREMENT,
        Ctenar_ID INTEGER NOT NULL,
        Kus_ID INTEGER NOT NULL,
        Datum_Od TEXT NOT NULL,
        Datum_Do TEXT NOT NULL,
        Vraceno TEXT NOT NULL DEFAULT 'Ne',
        FOREIGN KEY (Ctenar_ID) REFERENCES Seznam_Ctenaru(Ctenar_ID),
        FOREIGN KEY (Kus_ID) REFERENCES Seznam_Kusu(Kus_ID)
    );

    CREATE TABLE IF NOT EXISTS Seznam_Rezervaci (
        Rezervace_ID INTEGER PRIMARY KEY AUTOINCREMENT,
        Ctenar_ID INTEGER NOT NULL,
        Kniha_ID INTEGER NOT NULL,
        Datum_Od TEXT NOT NULL,
        Datum_Do TEXT NOT NULL,
        Uskutecneno TEXT NOT NULL DEFAULT 'Ne',
        FOREIGN KEY (Ctenar_ID) REFERENCES Seznam_Ctenaru(Ctenar_ID),
        FOREIGN KEY (Kniha_ID) REFERENCES Seznam_Knih(Kniha_ID)
    );
";
createCmd.ExecuteNonQuery(); // až sem s AI - já navrhl strukturu, řešil, kam patří "NOT NULL", názvy, jednotlivé tabulky, proměnné a korekci, zda to dává smysl

while (whileCis == 0)
{
    Console.WriteLine("Zadejte na číselné stupnici (0-15) požadovanou akci.");
    Console.WriteLine("Stiskněte:");
    Console.WriteLine("0 pro ukončení");
    Console.WriteLine("1 pro správu uživatelů");
    Console.WriteLine("2 pro změnu operátora");
    Console.WriteLine("3 pro správu knih");
    Console.WriteLine("Zbytek bude doplněn.");

    Console.Write("Zadejte:");
    string menu = Console.ReadLine();
    Console.WriteLine("");
    Console.WriteLine("");

    if (menu == "0")
    {
        whileCis++;
        Console.WriteLine("Aplikace bude ukončena.");
    }
    else if (menu == "1")
    {
        upravaInfoUzivateleCis = 0;
        SpravaUzivateluCis = 0;
        while (SpravaUzivateluCis == 0)
        {
            Console.WriteLine("Stiskněte:");
            Console.WriteLine("0 pro ukončení této sekce,");
            Console.WriteLine("1 pro přidání nového uživatele,");
            Console.WriteLine("2 pro odebrání stávajícího uživatele,");
            Console.WriteLine("3 pro úpravu údajů stávajícího uživatele");
            Console.Write("Zadejte:");
            string spravaUzivatelu = Console.ReadLine();

            if (spravaUzivatelu == "0") { SpravaUzivateluCis++; }
            else if (spravaUzivatelu == "1")
            {
                Console.WriteLine("Přidání nového uživatele");
            }
            else if (spravaUzivatelu == "2")
            {
                Console.WriteLine("Odebrání stávajícího uživatele");
            }
            else if (spravaUzivatelu == "3")
            {
                upravaInfoUzivateleCis = 0;
                while (upravaInfoUzivateleCis == 0) //Úprava údajů uživatele
                {
                    Console.WriteLine("Úprava údajů stávajícího uživatele");
                    Console.WriteLine("Který údaj chcete upravit?");
                    Console.WriteLine("0 pro ukončení nabídky,");
                    Console.WriteLine("1 pro změnu jména,");
                    Console.WriteLine("2 pro změnu příjmení,");
                    Console.WriteLine("3 pro změnu e-mailové adresy,");
                    Console.WriteLine("4 pro změnu tel. čísla,");
                    Console.WriteLine("5 pro změnu čísla průkazky,");
                    Console.WriteLine("6 pro změnu statusu čtenáře na zaměstnance");

                    string upravaInfoUzivatele = Console.ReadLine();

                    if (upravaInfoUzivatele == "0") { upravaInfoUzivateleCis++; }
                    else if (upravaInfoUzivatele == "1") { Console.WriteLine("Změna jména"); }
                    else if (upravaInfoUzivatele == "2") { Console.WriteLine("Změna příjmení"); }
                    else if (upravaInfoUzivatele == "3") { Console.WriteLine("Změna e-mailové adresy"); }
                    else if (upravaInfoUzivatele == "4") { Console.WriteLine("Změna tel. čísla"); }
                    else if (upravaInfoUzivatele == "5") { Console.WriteLine("Změna čísla průkazky"); }
                    else if (upravaInfoUzivatele == "6") { Console.WriteLine("Změna statusu čtenáře na zaměstnance"); }
                    else { Console.WriteLine("Zadejte znovu hodnotu."); }
                }
            }
            else
            {
                Console.WriteLine("Zadejte znovu hodnotu.");
            }
        }
    }
    else if (menu == "2")
    {
        Console.WriteLine("Todle neni Vodafone.");
    }
    else if (menu == "3")
    {
        spravaKnihCis = 0;
        Console.WriteLine("Správa knih");
        while (spravaKnihCis == 0)
        {
            Console.WriteLine("Stiskněte:");
            Console.WriteLine("0 pro ukončení nabídky,");
            Console.WriteLine("1 pro založení nové knihy,");
            Console.WriteLine("2 pro upravení stávající knihy,");
            Console.WriteLine("3 pro zobrazení informací o knize");
            Console.Write("Zadejte:");
            string spravaKnih = Console.ReadLine();
            Console.WriteLine("");

            if (spravaKnih == "0")
            {
                Console.WriteLine("Ukončení nabídky");
                spravaKnihCis++;
            }
            else if (spravaKnih == "1")
            {
                Console.WriteLine("Založení nové knihy");
            }
            else if (spravaKnih == "2")
            {
                Console.WriteLine("Upravení stávající knihy");
            }
            else if (spravaKnih == "3")
            {
                Console.WriteLine("Zobrazení informací o knize");
            }
            else
            {
                Console.WriteLine("Zadejte znovu hodnotu.");
            }
        }
    }
    else if (menu == "4" || menu == "5" || menu == "6" || menu == "7" || menu == "8" || menu == "9" || menu == "10" || menu == "11" || menu == "12" || menu == "13" || menu == "14" || menu == "15")
    {
        Console.WriteLine("Bude doplněno.");
    }
    else
    {
        Console.WriteLine("Opakujte vstup.");
    }
    Console.WriteLine("------------------------------------------------------------------------------------------ Filip Turek na tři");
}