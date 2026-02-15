using System;
using System.Collections.Generic;
using System.Text.Json;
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
                        Console.Write("Neue Aufgabe:");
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
                    // Aufgabe löschen
                   
                        // Alle Aufgaben anzeigen
                        Console.WriteLine("\n=== DEINE AUFGABEN ===");
                        int nr = 1;  // ← Anderer Name!
                        foreach (string aufgabe in aufgaben)
                        {
                            Console.WriteLine($"{nr}. {aufgabe}");
                            nr++;
                        }

                        // Frage nach Nummer
                        Console.Write("\nWelche Aufgabe löschen? (Nummer): ");
                        if (!int.TryParse(Console.ReadLine(), out int loeschNummer))
                        {
                            Console.WriteLine("❌ Ungültige Eingabe!");
                            break;
                        }

                        // Index berechnen
                        int loeschIndex = loeschNummer - 1;

                        // Prüfe und lösche
                        if (loeschIndex >= 0 && loeschIndex < aufgaben.Count)
                        {
                            string geloeschteAufgabe = aufgaben[loeschIndex];
                            aufgaben.RemoveAt(loeschIndex);
                            Console.WriteLine($"✅ Aufgabe \"{geloeschteAufgabe}\" wurde gelöscht!");
                        }
                        else
                        {
                            Console.WriteLine("❌ Ungültige Nummer!");
                        }
                        break;


                    case 4:
                        // Alle löschen
                        if (aufgaben.Count == 0)
                        {
                            Console.WriteLine("Liste ist bereits leer!");
                            break;
                        }

                        Console.Write("Wirklich ALLE Aufgaben löschen? (j/n): ");
                        string antwort = Console.ReadLine()?.ToLower();

                        if (antwort == "j" || antwort == "ja")
                        {
                            aufgaben.Clear();
                            Console.WriteLine("Alle Aufgaben wurden gelöscht!");
                        }
                        else
                        {
                            Console.WriteLine("Abgebrochen!");
                        }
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





