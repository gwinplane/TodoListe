# 📝 TodoListe

Eine interaktive Konsolen-Anwendung zur Verwaltung von Aufgaben.

## 📖 Beschreibung

Mein drittes C#-Projekt im Rahmen meiner 5-monatigen Lernreise zum Junior C# Developer.  
Die TodoListe demonstriert den Umgang mit Collections, Menü-Systemen und User Input.

## ✨ Features

- ✅ **Aufgabe hinzufügen** - Neue Aufgaben zur Liste hinzufügen
- 📋 **Alle anzeigen** - Übersicht aller Aufgaben mit Nummerierung
- ❌ **Einzelne löschen** - Aufgabe nach Nummer entfernen
- 🗑️ **Alle löschen** - Komplette Liste leeren (mit Bestätigung)
- 🚪 **Beenden** - Programm sauber beenden

## 🛠️ Technologien

- **Sprache:** C# 12
- **Framework:** .NET 8
- **IDE:** Visual Studio 2022
- **Versionskontrolle:** Git & GitHub

## 🎯 Gelernte Konzepte

### Collections
- `List<T>` - Dynamische Liste
- `.Add(item)` - Element hinzufügen
- `.RemoveAt(index)` - Element an Position löschen
- `.Clear()` - Alle Elemente löschen
- `.Count` - Anzahl der Elemente

### Kontrollstrukturen
- `while (true)` - Endlos-Schleife für Menü
- `switch` - Mehrweg-Verzweigung
- `foreach` - Iteration durch Collection

### String-Operationen
- `.IsNullOrWhiteSpace()` - Validierung
- `.ToLower()` - Kleinbuchstaben
- String Interpolation: `$"{variable}"`

### User Input
- `Console.ReadLine()` - Eingabe lesen
- `int.TryParse()` - Sichere Konvertierung
- Validierung & Fehlerbehandlung

## 🚀 Installation & Nutzung

### Voraussetzungen
- .NET 8 SDK
- Visual Studio 2022 (oder VS Code mit C# Extension)

### Ausführen
```bash
# Repository klonen
git clone https://github.com/gwinplane/TodoListe.git

# In Verzeichnis wechseln
cd TodoListe

# Programm starten
dotnet run
```

### Oder in Visual Studio
1. Solution öffnen
2. F5 drücken

## 📸 Screenshots
```
=== TODO LISTE ===
1. Aufgabe hinzufügen
2. Alle Aufgaben anzeigen
3. Aufgabe löschen
4. Alle löschen
5. Beenden

Wähle eine Option: 1
Neue Aufgabe: Einkaufen gehen
✅ Aufgabe hinzugefügt!
```

## 🔄 Verbesserungsmöglichkeiten

**Aktuell:** Liste wird nur im RAM gespeichert (temporär)

**Geplant für später:**
- [ ] Persistenz: Aufgaben in Datei speichern
- [ ] Aufgaben als erledigt markieren
- [ ] Fälligkeitsdatum hinzufügen
- [ ] Kategorien/Tags
- [ ] Suchfunktion
- [ ] Sortierung (nach Datum, Priorität)

## 📚 Teil meiner Lernreise

Dies ist Projekt #3 von vielen auf meinem Weg zum Junior C# Developer.

**Vorherige Projekte:**
1. [Taschenrechner](https://github.com/gwinplane/CSharp-Learning)
2. [Zahlen-Rate-Spiel](https://github.com/gwinplane/Zahlen-Rate-Spiel)

**Nächste Schritte:**
- Arrays & weitere Collections
- Dateiverwaltung (Persistenz!)
- OOP - Klassen & Objekte

## 📝 Lizenz

Lernprojekt - Frei verwendbar

## 🤝 Kontakt

GitHub: [@gwinplane](https://github.com/gwinplane)