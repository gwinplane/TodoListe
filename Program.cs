using System;
using System.Collections.Generic;
namespace TodoListe
    {
    class Program
        {
        static void Main(string[] args) 
        {
            
          
            
            List<string> aufgaben = new List<string>();

            

            while (true) // Endlosschleife, bis der Benutzer sich entscheidet zu beenden
            {
                Console.WriteLine("\n=== TODO LISTE ===");
                Console.WriteLine("1. Aufgabe hinzufügen");
                Console.WriteLine("2. Alle Aufgaben anzeigen");
                Console.WriteLine("3. Aufgabe löschen");
                Console.WriteLine("4. Alle löschen");
                Console.WriteLine("5. Beenden");
                Console.Write("\nWähle eine Option: ");// Benutzer zur Eingabe auffordern

                // INPUT LESEN
                if (!int.TryParse(Console.ReadLine(), out int wahl))
                {
                    Console.WriteLine("Ungültige Eingabe!");
                    continue;  // Zurück zum Anfang!
                }

                // SWITCH - Reagiere auf Wahl
                switch (wahl)
                {
                    case 1:
                        // Aufgabe hinzufügen
                        Console.Write("Neue Aufgabe: ");
                        string neueAufgabe = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(neueAufgabe))
                        {
                            aufgaben.Add(neueAufgabe);
                            Console.WriteLine("Aufgabe hinzugefügt!");
                        }
                        else
                        {
                            Console.WriteLine("Aufgabe darf nicht leer sein!");
                        }
                        break;
                    case 2:
                        // Alle Aufgaben anzeigen
                        Console.WriteLine("\n=== DEINE AUFGABEN ===");

                        if (aufgaben.Count == 0)
                        {
                            Console.WriteLine("Keine Aufgaben vorhanden!");
                        }
                        else
                        {
                            int nummer = 1;
                            foreach (string aufgabe in aufgaben)
                            {
                                Console.WriteLine($"{nummer}. {aufgabe}");
                                nummer++;
                            }
                        }
                        break;
                    case 3:
                        Console.WriteLine("Option 3 gewählt!");
                        break;
                    case 4:
                        Console.WriteLine("Option 4 gewählt!");
                        break;
                    case 5:
                        Console.WriteLine("Auf Wiedersehen!");
                        return;  // Beendet Main → Programm endet!
                    default:
                        Console.WriteLine("Ungültige Option!");
                        break;
                }
            }






        }

        


                



        }   

   };





