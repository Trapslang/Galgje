namespace galGjE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = [
                "school",
                "hallo",
                "appel",
                "hottentottententententoonstellingsvoorbereidingsprogrammameetingkaartjesverkooplocketsleutelhanger",
                "meervoudigepersoonlijkheidsstoornis",
                "aansprakelijkheidswaardevaststellingsveranderingen",
                "kindercarnavalsoptochtvoorbereidingswerkzaamhedencomitéleden",
                "Chronischevermoeidheidssyndroom",
                "Accountantadministratieconsulent",
                "Geneesmiddelenvergoedingssysteem",
                "Medeverantwoordelijkheidsheffing",
                "Lagekostenluchtvaartmaatschappij",
                "Arbeidsongeschiktheidsverzekering",
                "Chloorfluorkoolwaterstofverbinding",
                "Hippopotomonstrosesquippedaliofobie",
                "Elektriciteitsproductiemaatschappij",
                "Zandzeepsodemineraalwatersteenstralen",
                "3.1415926535897932384626433832795028841971693993751058209749445923078164062862089986280348253421170679"
            ];

            // Vraag om de moeilijkheidsgraad
            Console.WriteLine("Kies een moeilijkheidsgraad:");
            Console.WriteLine("1. Makkelijk (8 levens)");
            Console.WriteLine("2. Gemiddeld (6 levens)");
            Console.WriteLine("3. Moeilijk (4 levens)");
            Console.Write("Maak je keuze (1, 2 of 3): ");

            string keuze = Console.ReadLine();
            int maxHp = 6; // Standaard op Gemiddeld zetten

            switch (keuze)
            {
                case "1":
                    maxHp = 8;
                    break;
                case "2":
                    maxHp = 6;
                    break;
                case "3":
                    maxHp = 4;
                    break;
                default:
                    Console.WriteLine("Ongeldige keuze. Gemiddeld wordt gekozen.");
                    maxHp = 6;
                    break;
            }

            int Hp = maxHp;

            // Haal de juiste set tekeningen op op basis van het gekozen aantal levens
            string[] galgStadia = GeefGalgStadia(maxHp);

            Random r = new Random();
            int woordindex = r.Next(list.Count);
            string woord = list[woordindex].ToLower();

            List<char> geradenLetters = new List<char>();

            Console.WriteLine("\nBEGIN MET HET RADEN VAN JE WOORD (er is een kans dat het een getal is)\n");

            while (Hp > 0)
            {
                // Print de tekening behorend bij de huidige staat van het spel
                int stadiaIndex = maxHp - Hp;
                Console.WriteLine(galgStadia[stadiaIndex]);
                Console.WriteLine();

                for (int i = 0; i < woord.Length; i++)
                {
                    if (geradenLetters.Contains(woord[i]))
                    {
                        Console.Write(woord[i]);
                    }
                    else
                    {
                        Console.Write("_");
                    }
                }

                bool volledigGeraden = true;

                for (int i = 0; i < woord.Length; i++)
                {
                    if (!geradenLetters.Contains(woord[i]))
                    {
                        volledigGeraden = false;
                        break;
                    }
                }

                if (volledigGeraden)
                {
                    Console.WriteLine("\n\nProficiat! Je hebt het woord geraden!");
                    break;
                }

                Console.Write("\n\nRaad een letter: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Voer een letter in!");
                    continue;
                }

                char rizard = char.ToLower(input[0]);

                if (geradenLetters.Contains(rizard))
                {
                    Console.WriteLine("Die letter heb je al geraden!");
                    continue;
                }

                geradenLetters.Add(rizard);

                if (woord.Contains(rizard))
                {
                    Console.WriteLine("Juist!");
                }
                else
                {
                    Hp--;
                    Console.WriteLine($"Fout! HP over: {Hp}");
                }

                Console.WriteLine("\n----------------------------------");
            }

            if (Hp <= 0)
            {
                Console.WriteLine(galgStadia[maxHp]);
                Console.WriteLine($"\nJe hebt verloren!");
                Console.WriteLine($"Het woord was: {woord}");
            }
        }

        // Functie die een array van tekeningen teruggeeft op basis van het aantal levens
        static string[] GeefGalgStadia(int maxHp)
        {
            if (maxHp == 8) // Makkelijk (8 stappen)
            {
                return [
                    @"",
                    @"
                      =========",
                    @"
                          |
                          |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                          |
                          |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                          |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                      |   |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                     /    |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                     / \  |
                      ========="
                ];
            }
            else if (maxHp == 4) // Moeilijk (4 stappen)
            {
                return [
                    @"",
                    @"
                      +---+
                      |   |
                          |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                      |   |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                     / \  |
                      ========="
                ];
            }
            else // Gemiddeld (6 stappen)
            {
                return [
                    @"",
                    @"
                      +---+
                      |   |
                          |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                          |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                      |   |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                      =========",
                    @"
                      +---+
                      |   |
                      O   |
                     /|\  |
                     / \  |
                      ========="
                ];
            }
        }
    }
}