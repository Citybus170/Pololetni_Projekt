using System;
using System.ComponentModel.Design;
using System.Numerics;
using Microsoft.Data.Sqlite;

int whileCis = 0;
int SpravaUzivateluCis = 0;
int upravaInfoUzivateleCis = 0;
int spravaKnihCis = 0;
int vypujckyRezervaceCis = 0;
int vyhledavaniStatistikaCis = 0;
int prihlasovaniCis = 0;
int upravaInfoKnizkyCis = 0;
int upravaKnihCis = 0;
int vyhledevaniCis = 0;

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
        Kontakt_Email TEXT NOT NULL,
        Heslo TEXT NOT NULL,
        Klasifikace TEXT NOT NULL DEFAULT 'Ctenar' 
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

while (prihlasovaniCis == 0)
{
    Console.WriteLine("Zadejte číslo průkazu:");
    string prihlaseniPrukaz = Console.ReadLine();
    Console.WriteLine("Zadejte heslo:");
    string prihlaseni = Console.ReadLine();
    if (prihlaseni == "1234")
    {
        prihlasovaniCis++;
        /*
         if (druh_uzivatele == admin)
        whileCis = 0;
        else if (druh_uzivatele == randomak)
        whileCis = 767200;
         */
    }
}



while (whileCis == 0)
{
    Console.WriteLine("Zadejte na číselné stupnici (0-5) požadovanou akci.");
    Console.WriteLine("Stiskněte:");
    Console.WriteLine("0 pro ukončení");
    Console.WriteLine("1 pro správu uživatelů");
    Console.WriteLine("2 pro změnu operátora");
    Console.WriteLine("3 pro správu knih");
    Console.WriteLine("4 pro vytvoření výpůjčky/rezervace");
    Console.WriteLine("5 pro vyhledávání a statistiku");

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

                Console.Write("Zadejte jméno: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení uživatele bez uložení)");
                string jmeno = Console.ReadLine();

                if (jmeno == "0")
                {
                    Console.WriteLine("Akce zrušena. Návrat do menu...");
                }
                else
                {

                    Console.Write("Zadejte příjmení: ");
                    string prijmeni = Console.ReadLine();

                    Console.Write("Zadejte telefonní číslo: ");
                    string kontaktTel = Console.ReadLine();

                    Console.Write("Zadejte e-mailovou adresu: ");
                    string kontaktEmail = Console.ReadLine();

                    Console.Write("Zadejte (a zapamatujte si 🤞) heslo: ");
                    string heslo = Console.ReadLine();

                    Console.Write("Zadejte status uživatele (Ctenar/Spravce). Před stisknutím klávesy ENTER si řádně zkontrolujte chyby. Musí to být přesně tak, jak je v závorkách: ");
                    string status = Console.ReadLine();

                    if (status == "Spravce" || status == "Ctenar")
                    {
                        string datumRegistrace = DateTime.Now.ToString("yyyy-MM-dd"); //mám od AI

                        var insertCtenar = connection.CreateCommand();    //z AI odsud po následující poznámku + moje drobňounké úpravy
                        insertCtenar.CommandText = @"
    INSERT INTO Seznam_Ctenaru (Jmeno, Prijmeni, Datum_Registrace, Kontakt_Tel, Kontakt_Email, Heslo, Klasifikace) 
    VALUES ($jmeno, $prijmeni, $datum, $tel, $email, $heslo, $status)";

                        insertCtenar.Parameters.AddWithValue("$jmeno", jmeno);
                        insertCtenar.Parameters.AddWithValue("$prijmeni", prijmeni);
                        insertCtenar.Parameters.AddWithValue("$datum", datumRegistrace);
                        insertCtenar.Parameters.AddWithValue("$tel", kontaktTel);
                        insertCtenar.Parameters.AddWithValue("$email", kontaktEmail);
                        insertCtenar.Parameters.AddWithValue("$heslo", heslo);
                        insertCtenar.Parameters.AddWithValue("$status", status);

                        insertCtenar.ExecuteNonQuery(); //až sem

                        Console.WriteLine("\nUživatel " + jmeno + " " + prijmeni + " byl úspěšně uložen do databáze!");
                    }
                    else
                    {
                        Console.WriteLine("Zadal/a jste chybný status. To není tak těžké napsat slovo, ne? To zvládne aji cvičená opice. Fakt. Není to sarkasmus. Opice umí replikovat to, co vidí, pokud zrovna nevidí křížek... Narozdíl od Vás jsou aspoň roztomiloučké... Co s Váma... Budete muset znova... Zamyslete se nad tím, zda je pro Vás tato práce ideální... V ZOO prý poptávají někoho na pozici Lovná zvěř, to by Vám sedlo. Nebo můžete si profesionálně hrát na politiky za Motoristy nebo Svobodné.");
                    }

                }
            }

            else if (spravaUzivatelu == "2")
            {
                Console.WriteLine("Odebrání stávajícího uživatele");

                Console.Write("Zadejte číslo průkazky (ID) uživatele, kterého chcete smazat: ");
                string NicitelSvetu = Console.ReadLine();
                var delCmd = connection.CreateCommand();
                delCmd.CommandText = "DELETE FROM Seznam_Ctenaru WHERE Ctenar_ID = $id";
                delCmd.Parameters.AddWithValue("$id", NicitelSvetu);

                int radek = delCmd.ExecuteNonQuery();
                if (radek > 0) Console.WriteLine("Uživatel s ID " + NicitelSvetu + " byl úspěšně vymazán.");
                else Console.WriteLine("Chyba: Uživatel s tímto ID neexistuje.");

            }
            else if (spravaUzivatelu == "3")
            {
                upravaInfoUzivateleCis = 0;
                while (upravaInfoUzivateleCis == 0) //Úprava údajů uživatele
                {
                    Console.WriteLine("Úprava údajů stávajícího uživatele");
                    Console.Write("Zadejte ID uživatele, kterého chcete upravit (nebo zadejte 0 pro návrat): ");
                    string idUzivatele = Console.ReadLine();

                    if (idUzivatele == "0")
                    {
                        upravaInfoUzivateleCis++;
                        continue;
                    }

                    Console.WriteLine("\nKterý údaj chcete upravit uživatele s ID " + idUzivatele + "?");

                    Console.WriteLine("0 pro ukončení nabídky,");
                    Console.WriteLine("1 pro změnu jména,");
                    Console.WriteLine("2 pro změnu příjmení,");
                    Console.WriteLine("3 pro změnu e-mailové adresy,");
                    Console.WriteLine("4 pro změnu tel. čísla,");
                    Console.WriteLine("5 pro změnu statusu");

                    string upravaInfoUzivatele = Console.ReadLine();

                    if (upravaInfoUzivatele == "0") { upravaInfoUzivateleCis++; }
                    else if (upravaInfoUzivatele == "1")

                    {
                        Console.WriteLine("Změna jména");

                        Console.Write("Zadejte nové jméno: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení uživatele bez uložení)");
                        string noveJmeno = Console.ReadLine();
                        if (noveJmeno == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand(); //toto mám od AI odsud
                            cmd.CommandText = "UPDATE Seznam_Ctenaru SET Jmeno = $jmeno WHERE Ctenar_ID = $id";

                            cmd.Parameters.AddWithValue("$jmeno", noveJmeno);
                            cmd.Parameters.AddWithValue("$id", idUzivatele);

                            int ovlivneneRadky = cmd.ExecuteNonQuery(); //až sem, kde mam drobnou upravu

                            if (ovlivneneRadky == 0)
                            {
                                Console.WriteLine("Chyba: Uživatel s ID " + idUzivatele + " nebyl nalezen!");
                            }
                            else
                            {
                                Console.WriteLine("Jméno bylo úspěšně změněno!");
                            }
                        }
                    }

                    else if (upravaInfoUzivatele == "2")
                    {
                        Console.WriteLine("Změna příjmení");

                        Console.Write("Zadejte nové příjmení: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení uživatele bez uložení)");
                        string noveJmeno = Console.ReadLine();
                        if (noveJmeno == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Ctenaru SET Prijmeni = $jmeno WHERE Ctenar_ID = $id";

                            cmd.Parameters.AddWithValue("$jmeno", noveJmeno);
                            cmd.Parameters.AddWithValue("$id", idUzivatele);

                            int ovlivneneRadky = cmd.ExecuteNonQuery();

                            if (ovlivneneRadky == 0)
                            {
                                Console.WriteLine("Chyba: Uživatel s ID " + idUzivatele + " nebyl nalezen!");
                            }
                            else
                            {
                                Console.WriteLine("Příjmení bylo úspěšně změněno!");
                            }
                        }
                    }
                    else if (upravaInfoUzivatele == "3")
                    {
                        Console.WriteLine("Změna e-mailové adresy");

                        Console.Write("Zadejte novou e-mailovou adresu: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení uživatele bez uložení)");
                        string noveJmeno = Console.ReadLine();
                        if (noveJmeno == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Ctenaru SET Kontakt_Email = $jmeno WHERE Ctenar_ID = $id";

                            cmd.Parameters.AddWithValue("$jmeno", noveJmeno);
                            cmd.Parameters.AddWithValue("$id", idUzivatele);

                            int ovlivneneRadky = cmd.ExecuteNonQuery();

                            if (ovlivneneRadky == 0)
                            {
                                Console.WriteLine("Chyba: Uživatel s ID " + idUzivatele + " nebyl nalezen!");
                            }
                            else
                            {
                                Console.WriteLine("E-mailová adresa byla úspěšně změněna! Třikrát hurá!");
                            }
                        }
                    }
                    else if (upravaInfoUzivatele == "4")
                    {
                        Console.WriteLine("Změna tel. čísla");

                        Console.Write("Zadejte nové telefonní číslo: (Pokud jste se překlikl/a, napište slovo telefon pro ukončení založení uživatele bez uložení)");
                        string noveJmeno = Console.ReadLine();
                        if (noveJmeno == "telefon")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Ctenaru SET Kontakt_Tel = $jmeno WHERE Ctenar_ID = $id";

                            cmd.Parameters.AddWithValue("$jmeno", noveJmeno);
                            cmd.Parameters.AddWithValue("$id", idUzivatele);

                            int ovlivneneRadky = cmd.ExecuteNonQuery();

                            if (ovlivneneRadky == 0)
                            {
                                Console.WriteLine("Chyba: Uživatel s ID " + idUzivatele + " nebyl nalezen!");
                            }
                            else
                            {
                                Console.WriteLine("Telefonní číslo bylo úspěšně změněno! Ejchuchu");
                            }
                        }
                    }

                    else if (upravaInfoUzivatele == "5")
                    {
                        Console.WriteLine("Změna statusu");
                        Console.Write("Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení uživatele bez uložení.");
                        string noveJmeno = Console.ReadLine();
                        if (noveJmeno != "0")
                        {

                            var cmdHledat = connection.CreateCommand(); //odsud to tvořilo AI. Já napsal pseudokód, ono to z lidštiny převedlo do C#vštiny
                            /*
                             Ten pseudokód:
                            if (stringKlasifikace == "Ctenar")
                            {Vraz do te tabulky do Klasifikace Spravce }
                            else if (stringKlasifikace == "Spravce")
                            {Vraz do te tabulky do Klasifikace Ctenar}
                            else{Console.WriteLine("Nepovedlo se, uzivatel ma neplatnou roli");}
                             */
                            cmdHledat.CommandText = "SELECT Klasifikace FROM Seznam_Ctenaru WHERE Ctenar_ID = $id";
                            cmdHledat.Parameters.AddWithValue("$id", idUzivatele);

                            string stavajiciKlasifikace = cmdHledat.ExecuteScalar()?.ToString();

                            string novaKlasifikace = "";

                            if (stavajiciKlasifikace == "Ctenar")
                            {
                                novaKlasifikace = "Spravce";
                            }
                            else if (stavajiciKlasifikace == "Spravce")
                            {
                                novaKlasifikace = "Ctenar";
                            }

                            if (novaKlasifikace != "")
                            {
                                var cmdZmenit = connection.CreateCommand();
                                cmdZmenit.CommandText = "UPDATE Seznam_Ctenaru SET Klasifikace = $nova WHERE Ctenar_ID = $id";
                                cmdZmenit.Parameters.AddWithValue("$nova", novaKlasifikace);
                                cmdZmenit.Parameters.AddWithValue("$id", idUzivatele);
                                cmdZmenit.ExecuteNonQuery();

                                Console.WriteLine("Hotovo! Uživatel s ID " + idUzivatele + " byl změněn na: " + novaKlasifikace);
                            }
                            else
                            {
                                Console.WriteLine("Nepovedlo se, uživatel má neplatnou roli nebo neexistuje.");
                            }

                        }
                        else { Console.WriteLine("Zadejte znovu hodnotu."); }
                    }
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

                Console.Write("Zadejte Název: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení založení knihy bez uložení)");
                string nazev = Console.ReadLine();

                if (nazev == "0")
                {
                    Console.WriteLine("Akce zrušena. Návrat do menu...");
                }
                else
                {

                    Console.Write("Zadejte jméno a příjmení autora: ");
                    string autor = Console.ReadLine();

                    Console.Write("Zadejte ISBN: ");
                    string isbn = Console.ReadLine();

                    Console.Write("Zadejte rok vydání: ");
                    string rok_Vydani = Console.ReadLine();

                    Console.Write("Zadejte kategorii: ");
                    string kategorie = Console.ReadLine();

                    var insertKniha = connection.CreateCommand();
                    insertKniha.CommandText = @"
    INSERT INTO Seznam_Knih (Nazev, Autor, ISBN, Rok_Vydani, Kategorie) 
    VALUES ($nazev, $autor, $isbn, $rok_Vydani, $kategorie)";

                    insertKniha.Parameters.AddWithValue("$nazev", nazev);
                    insertKniha.Parameters.AddWithValue("$autor", autor);
                    insertKniha.Parameters.AddWithValue("$isbn", isbn);
                    insertKniha.Parameters.AddWithValue("$rok_Vydani", rok_Vydani);
                    insertKniha.Parameters.AddWithValue("$kategorie", kategorie);

                    insertKniha.ExecuteNonQuery();

                    Console.WriteLine("\nKniha " + nazev + " byla úspěšně uložena do databáze!");
                }
            }
            else if (spravaKnih == "2")
            {
                upravaKnihCis = 0;
                while (upravaKnihCis == 0)
                {
                    Console.WriteLine("Upravení stávající knihy");
                    Console.Write("Zadejte ID knihy, kterou chcete upravit (nebo zadejte 0 pro návrat): ");
                    string idKnizky = Console.ReadLine();

                    if (idKnizky == "0")
                    {
                        upravaKnihCis++; // Toto ukončí cyklus a vrátí tě o úroveň výš
                        continue;
                    }

                    Console.WriteLine("\nKterý údaj knihy s ID " + idKnizky + " chcete upravit?");
                    Console.WriteLine("0 pro ukončení nabídky,");
                    Console.WriteLine("1 pro změnu názvu,");
                    Console.WriteLine("2 pro změnu autora,");
                    Console.WriteLine("3 pro změnu ISBN,");
                    Console.WriteLine("4 pro změnu roku vydání,");
                    Console.WriteLine("5 pro změnu kategorie,");
                    Console.WriteLine("6 pro změnu počtu kusů");

                    upravaInfoUzivateleCis = 0;
                    string upravaInfoKnizky = Console.ReadLine();

                    if (upravaInfoKnizky == "0")
                    {
                        Console.WriteLine("Akce zrušena. Návrat do menu...");
                        upravaKnihCis++;
                    }
                    else if (upravaInfoKnizky == "1")
                    {
                        Console.WriteLine("Změna názvu");
                        Console.Write("Zadejte nový název: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení změny jména bez uložení) ");
                        string novyNazev = Console.ReadLine();
                        if (novyNazev == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Knih SET Nazev = $nazev WHERE Kniha_ID = $id";
                            cmd.Parameters.AddWithValue("$nazev", novyNazev);
                            cmd.Parameters.AddWithValue("$id", idKnizky);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Název byl úspěšně změněn!");
                        }
                    }
                    else if (upravaInfoKnizky == "2")
                    {
                        Console.WriteLine("Změna autora");
                        Console.Write("Zadejte nového autora (lol): (Pokud jste se překlikl/a, stiskněte 0 pro ukončení změny jména bez uložení) ");
                        string novyNeco = Console.ReadLine();
                        if (novyNeco == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Knih SET Autor = $autor WHERE Kniha_ID = $id";
                            cmd.Parameters.AddWithValue("$autor", novyNeco);
                            cmd.Parameters.AddWithValue("$id", idKnizky);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Autor byl úspěšně změněn anebo parafráze Roberta Záruby ,,Přepsali jsme dějiny!''");
                        }
                    }
                    else if (upravaInfoKnizky == "3")
                    {
                        Console.WriteLine("Změna ISBN");
                        Console.Write("Zadejte nové ISBN: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení změny jména bez uložení) ");
                        string novyNeco = Console.ReadLine();
                        if (novyNeco == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Knih SET ISBN = $isbn WHERE Kniha_ID = $id";
                            cmd.Parameters.AddWithValue("$isbn", novyNeco);
                            cmd.Parameters.AddWithValue("$id", idKnizky);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("ISBN bylo úspěšně změněno!");
                        }
                    }
                    else if (upravaInfoKnizky == "4")
                    {
                        Console.WriteLine("Změna roku vydání");
                        Console.Write("Zadejte nový rok vydání: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení změny jména bez uložení) ");
                        string novyNeco = Console.ReadLine();
                        if (novyNeco == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Knih SET Rok_Vydani = $novyNeco WHERE Kniha_ID = $id";
                            cmd.Parameters.AddWithValue("$novyNeco", novyNeco);
                            cmd.Parameters.AddWithValue("$id", idKnizky);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Rok vydání byl úspěšně změněn!");
                        }
                    }
                    else if (upravaInfoKnizky == "5")
                    {
                        Console.WriteLine("Změna kategorie");
                        Console.Write("Zadejte novou kategorii: (Pokud jste se překlikl/a, stiskněte 0 pro ukončení změny jména bez uložení) ");
                        string novyNeco = Console.ReadLine();
                        if (novyNeco == "0")
                        {
                            Console.WriteLine("Akce zrušena. Návrat do menu...");
                        }
                        else
                        {
                            var cmd = connection.CreateCommand();
                            cmd.CommandText = "UPDATE Seznam_Knih SET Kategorie = $kategorie WHERE Kniha_ID = $id";
                            cmd.Parameters.AddWithValue("kategorie", novyNeco);
                            cmd.Parameters.AddWithValue("$id", idKnizky);
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Kategorie byla úspěšně změněna!");
                        }
                    }
                    else if (upravaInfoKnizky == "6")
                    {
                        Console.WriteLine("Změna počtu kusů");
                        Console.WriteLine("\nBude implementováno s kusovníkem.");
                    }
                    else
                    {
                        Console.WriteLine("Error 67: Skill issue");
                    }
                }


            }
            else
            {
                Console.WriteLine("Zadejte znovu hodnotu.");
            }

        }
    }



    else if (menu == "4")
    {

        vypujckyRezervaceCis = 0;
        while (vypujckyRezervaceCis == 0)
        {
            Console.WriteLine("Stiskněte:");
            Console.WriteLine("0 pro ukončení této sekce,");
            Console.WriteLine("1 pro vytvoření nové výpůjčky,");
            Console.WriteLine("2 pro úpravu existující výpůjčky,");
            Console.WriteLine("3 pro vytvoření nové rezervace,");
            Console.WriteLine("4 pro úpravu stávající rezervace");
            Console.Write("Zadejte:");
            string vypujckyRezervace = Console.ReadLine();
            if (vypujckyRezervace == "0")
            {
                Console.WriteLine("Tato sekce bude ukončena.");
                vypujckyRezervaceCis++;
            }
            else if (vypujckyRezervace == "1")
            {
                Console.WriteLine("Vytvoření nové výjpůjčky");
            }
            else if (vypujckyRezervace == "2")
            {
                Console.WriteLine("Úprava existující výpůjčky");
            }
            else if (vypujckyRezervace == "3")
            {
                Console.WriteLine("Vytvoření nové rezervace");
            }
            else if (vypujckyRezervace == "4")
            {
                Console.WriteLine("Úprava nové rezervace");
            }
            else
            {
                Console.WriteLine("Zadejte znovu hodnotu.");
            }
        }
    }
    else if (menu == "5")
    {
        vyhledavaniStatistikaCis = 0;
        while (vyhledavaniStatistikaCis == 0)
        {
            Console.WriteLine("Stiskněte:");
            Console.WriteLine("0 pro ukončení této sekce,");
            Console.WriteLine("1 pro vyhledávání,");
            Console.WriteLine("2 pro statistiku,");
            Console.Write("Zadejte:");
            string vyhledavaniStatistika = Console.ReadLine();
            if (vyhledavaniStatistika == "0")
            {
                Console.WriteLine("Tato sekce bude ukončena.");
                vyhledavaniStatistikaCis++;
            }
            else if (vyhledavaniStatistika == "1")
            {
                Console.WriteLine("Vyhledávání");
                vyhledevaniCis = 0;
                while (vyhledevaniCis == 0)
                {
                    Console.WriteLine("Zadejte hledaný výraz (V případě, že chcete opustit menu, napište ,,ChybaChyba'':");
                    string vyhledavani = Console.ReadLine();
                    string vyhledame = "%" + vyhledavani + "%";
                    if (vyhledavani == "ChybaChyba")
                    {
                        vyhledevaniCis++;
                    }
                    else
                    {
                        List<string> Kniha_IDPole = new List<string>();
                        int Kniha_IDCis = 0;
                        List<string> NazevPole = new List<string>();
                        int NazevCis = 0;
                        List<string> AutorPole = new List<string>();
                        int AutorCis = 0;
                        List<string> ISBNPole = new List<string>();
                        int ISBNCis = 0;
                        List<string> Rok_VydaniPole = new List<string>();
                        int Rok_VydaniCis = 0;
                        List<string> KategoriePole = new List<string>();
                        int KategorieCis = 0;

                        var cmd = connection.CreateCommand();
                        cmd.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE Nazev LIKE $hledano";
                        cmd.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader = cmd.ExecuteReader();


                        while (reader.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            NazevPole.Add(hotovaVec);
                        }

                        var cmd2 = connection.CreateCommand();
                        cmd2.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE Autor LIKE $hledano";
                        cmd2.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader2 = cmd2.ExecuteReader();
                        while (reader2.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            AutorPole.Add(hotovaVec);
                        }

                        var cmd3 = connection.CreateCommand();
                        cmd3.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE ISBN LIKE $hledano";
                        cmd3.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader3 = cmd3.ExecuteReader();
                        while (reader3.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            ISBNPole.Add(hotovaVec);
                        }

                        var cmd4 = connection.CreateCommand();
                        cmd4.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE Rok_Vydani LIKE $hledano";
                        cmd4.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader4 = cmd4.ExecuteReader();
                        while (reader4.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            Rok_VydaniPole.Add(hotovaVec);
                        }

                        var cmd5 = connection.CreateCommand();
                        cmd5.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE Kategorie LIKE $hledano";
                        cmd5.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader5 = cmd5.ExecuteReader();
                        while (reader5.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            KategoriePole.Add(hotovaVec);
                        }

                        var cmd6 = connection.CreateCommand();
                        cmd6.CommandText = "SELECT Kniha_ID, Nazev, Autor FROM Seznam_Knih WHERE Kniha_ID LIKE $hledano";
                        cmd6.Parameters.AddWithValue("$hledano", vyhledame);

                        using var reader6 = cmd6.ExecuteReader();
                        while (reader6.Read())
                        {

                            string idKnihy = reader.GetString(0);
                            string nazevKnihy = reader.GetString(1);
                            string autorKnihy = reader.GetString(2);

                            string hotovaVec = "- " + nazevKnihy + " [ID: " + idKnihy + "] od " + autorKnihy;
                            Kniha_IDPole.Add(hotovaVec);
                        }
                    }
                }
            }
            else if (vyhledavaniStatistika == "2")
            {
                Console.WriteLine("Statistika");
            }
            else
            {
                Console.WriteLine("Zadejte znovu hodnotu.");
            }
        }
    }
    else
    {
        Console.WriteLine("Opakujte vstup.");
    }
    Console.WriteLine("------------------------------------------------------------------------------------------ Filip Turek na tři");
}
