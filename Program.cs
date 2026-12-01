using System;
using System.Runtime.CompilerServices;

//Määritellään muuttujat
string lemmikinNimi = "";
int lemmikinIka = 0;
string lemmikinLaji = "";
int valinta = -1;
decimal aamuruoka = 0;
decimal iltaruoka = 0;
List<decimal> lenkit = new List<decimal>();
List<string> huomiot = new List<string>();

Tervehdys();
do
{
    Console.WriteLine();
    Console.WriteLine("*****************");
    Console.WriteLine("LEMMIKIN HOITOPÄIVÄKIRJA");
    Console.WriteLine("*****************");

    Console.WriteLine();
    Console.WriteLine("1. Lisää lemmikin tiedot");
    Console.WriteLine("2. Kirjaa ruokamäärä");
    Console.WriteLine("3. Kirjaa lenkki");
    Console.WriteLine("4. Lisää päivän huomioita");
    Console.WriteLine("5. Näytä päivän yhteenveto");
    Console.WriteLine("6. Näytä lemmikin nimi");
    Console.WriteLine("0. Lopeta ohjelma");

    Console.WriteLine();
    Console.Write("Valitse toiminto: ");

    valinta = Convert.ToInt32(Console.ReadLine());


    switch (valinta)
    {
        case 1:
            Console.WriteLine("Lemmikintietojen lisääminen");

            Console.Write("Anna lemmikin nimi:");
            lemmikinNimi = Console.ReadLine();

            Console.Write("Anna lemmikin ikä:");
            lemmikinIka = Convert.ToInt32(Console.ReadLine());

            Console.Write("Anna lemmikin laji:");
            lemmikinLaji = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Lemmikin tiedot tallennettu!");
            Console.WriteLine("---- LEMMIKIN TIEDOT ----");
            Console.WriteLine("Nimi: " + lemmikinNimi);
            Console.WriteLine("Ikä: " + lemmikinIka + " vuotta");
            Console.WriteLine("Laji: " + lemmikinLaji);
            Console.WriteLine("--------");
            break;

        case 2:
            
            //Alustetaan muuttujat
            decimal maara = 0;
            bool muunnosOnnistui = false; 

            while(!muunnosOnnistui || maara <= 0)
            {
                //Pyydetään käyttäjältä aamuruoka
                Console.Write("Anna aamuruoan määrä grammoina: ");

                //Muunnetaan syöte 
               muunnosOnnistui = decimal.TryParse(Console.ReadLine(), out maara);

                //Jos muunnos on virheellinen, pyydetään uusi
                if (!muunnosOnnistui || maara <= 0)
                {
                    Console.WriteLine("Virheellinen määrä!");
                } 
            }
            //Tallennetaan annettu määrä muuttujaan
            aamuruoka = maara;
            Console.WriteLine("Aamuruoan tallennus onnistui!");

            //Alustetaan iltaruoan muuttujat
            maara = 0;
            muunnosOnnistui = false;

            while (!muunnosOnnistui || maara <=0)
            {
                Console.Write("Anna iltaruoan määrä grammoina: ");
                muunnosOnnistui = decimal.TryParse(Console.ReadLine(), out maara);

                if(!muunnosOnnistui || maara <= 0)
                {
                    Console.WriteLine("Virheellinen määrä!");
                }
            }
            iltaruoka = maara;
            Console.WriteLine("Päivän ruokamäärät tallennettu!");
            break;

        case 3:
            //alustetaan muuttujat
            decimal kavely = 0;
            bool muunnos = false;

            while (!muunnos || kavely <= 0)
            {
                Console.Write("Ilmoita lenkin pituus: ");
                muunnos = decimal.TryParse(Console.ReadLine(), out kavely);

                if(!muunnos || kavely <= 0)
                {
                    Console.WriteLine("Virheellinen lenkin pituus!");
                }
            }

            decimal pituus = kavely;
            lenkit.Add(pituus);
            Console.WriteLine("Lenkki tallennettu!");

            break;

        case 4:
            Console.Write("Kirjoita päivän huomio: ");
            string huomio = Console.ReadLine();
            huomiot.Add(huomio);
            Console.WriteLine("Huomio tallennettu!");
            break;

        case 5:

            NaytaYhteenveto();
            break;

        case 6:
            Console.WriteLine("Lemmikin nimi");
            break;

        case 0:
            Console.WriteLine("Kiitos käytöstä!");
            break;

        default:
            Console.WriteLine("Virheellinen valinta");
            break;
        }
    }
    while (valinta != 0);

void Tervehdys()
{
    Console.WriteLine("Tervetuloa lemmikin hoitopäiväkirjaan!");
    Console.WriteLine("Mukavaa päivää lemmikkisi kanssa!");
}
void NaytaRuokailut(decimal aamu, decimal ilta)
{
    Console.WriteLine("RUOKAPÄIVÄKIRJA");

    decimal yhteensa = LaskeRuoat(aamu, ilta);

    if (yhteensa >= 500)
    {
        Console.WriteLine("Päivän ruokamäärä on vähintään 500g");
    }

    Console.WriteLine("Aamuruoka: " + aamu + " g");
    Console.WriteLine("Iltaruoka: " + ilta + " g");
    Console.WriteLine("Yhteensä: " + yhteensa + " g");
}
void NaytaLenkit(List<decimal> lenkit)
{
    Console.WriteLine();
    Console.WriteLine("Lenkkejä yhteensä: " + lenkit.Count + " kpl");

    decimal summa = 0;

    foreach (decimal lenkki in lenkit)
    {
        Console.WriteLine(lenkki + " km");
        summa += lenkki;
    }
}
void NaytaHuomiot(List<string> huomiot)
{
    Console.WriteLine();
    Console.WriteLine("Huomioita yhteensä: " + huomiot.Count + " kpl");

    if (huomiot.Count == 0)
    {
        Console.WriteLine("Tälle päivälle ei ole kirjattu huomioita");
    }
    else
    {
        foreach (string merkinta in huomiot)
            Console.WriteLine("- " + merkinta);
    }
}
void NaytaYhteenveto()
{
    Console.WriteLine();
    Console.WriteLine("PÄIVÄN YHTEENVETO");
    Console.WriteLine();

    //Kutsutaan tulostusmetodit
    NaytaRuokailut(aamuruoka, iltaruoka);
    NaytaLenkit(lenkit);
    NaytaHuomiot(huomiot);
}
decimal LaskeLenkit(List<decimal> lenkit)
{
    //Lasketaan lenkit yhteen
    decimal summa = 0;
    foreach (decimal lenkki in lenkit)
    {
        summa += lenkki;
    }
    return summa;
}
decimal LaskeRuoat(decimal aamu, decimal ilta)
{
    // Lasketaan paljonko ruokaa on annettu yhteensä
    decimal summa = 0;
        
    summa = aamu + ilta;
         
    return summa;
}




