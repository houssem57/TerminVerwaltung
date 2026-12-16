# TerminMeister

TerminMeister verwaltet Termine für Arzt, Arbeit, Familie und Amt in einer Windows-App. Jeder Benutzer meldet sich an und sieht nur seine eigenen Termine.

![Hauptfenster mit der Terminliste](docs/terminmeister.png)

**Technik:** C#, .NET 10, Windows Forms, SQLite, xUnit

## Funktionen

- Termine anlegen, bearbeiten und löschen
- Nach Kategorie filtern, vergangene Termine ein- und ausblenden
- Der nächste Termin steht immer oben
- Termin absagen: Das eigene Mailprogramm öffnet sich mit einer fertigen Absage
- Mehrere Benutzer auf einem PC

## Starten

Benötigt werden Windows und das [.NET 10 SDK](https://dotnet.microsoft.com/download). Eine Datenbank muss nicht eingerichtet werden.

```powershell
dotnet run --project TerminMeister
```

Tests ausführen:

```powershell
dotnet test
```

## Aufbau

| Ordner | Inhalt |
|:--|:--|
| `TerminMeister/Daten` | Datenbank, Benutzer, Termine und Absage-Text |
| `TerminMeister/Forms` | Anmeldung, Hauptfenster und Termin-Dialog |
| `TerminMeister.Tests` | Tests für Anmeldung, Termine und Absagen |

## Daten und Sicherheit

- Alle Daten liegen in `%LOCALAPPDATA%\TerminMeister\termine.db`. Für eine Sicherung genügt es, diese Datei zu kopieren.
- Passwörter werden nur als Hash gespeichert (PBKDF2 mit SHA-256 und Salt).
- Die Termine selbst sind nicht verschlüsselt. Wer Zugriff auf das Windows-Konto hat, kann die Datei lesen.
- Ein vergessenes Passwort lässt sich nicht zurücksetzen.
