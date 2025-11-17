# Aufgabe – Enums und Bit‑Flags

In dieser Aufgabe übst du den Umgang mit Aufzählungstypen (Enums) und Bit‑Flags.

## Teil 1: Aufzählungstyp `CoffeeSize`

1. Lege in der Datei `Program.cs` einen öffentlichen **enum** `CoffeeSize` an.
2. Der Aufzählungstyp soll die folgenden Mitglieder mit expliziten ganzzahligen Werten enthalten:
   * `Small = 1`
   * `Medium = 2`
   * `Large = 3`
3. Implementiere in der statischen Klasse `EnumTasks` eine Methode `GetCoffeePrice(CoffeeSize size)`, die abhängig von der Größe einen Preis zurückgibt:
   * `Small` → 1,50 €
   * `Medium` → 2,00 €
   * `Large` → 2,50 €
4. Nutze einen `switch`‑Ausdruck, um die Zuordnung übersichtlich abzubilden. Für unbekannte Werte wirf eine `ArgumentOutOfRangeException`.

## Teil 2: Bit‑Flags `Day`

1. Definiere einen [Flags]-Aufzählungstyp `Day` mit den Wochentagen. Jeder Wochentag soll einen Wert besitzen, der eine Zweierpotenz darstellt (z. B. Montag = 1, Dienstag = 2, Mittwoch = 4, Donnerstag = 8, Freitag = 16, Samstag = 32, Sonntag = 64). Ein weiteres Element `Weekend` darf die Kombination von `Samstag | Sonntag` sein.
2. Ergänze die statische Klasse `EnumTasks` um eine Methode `CombineDays(Day d1, Day d2)`, die mittels bitweisem ODER die beiden übergebenen Tage kombiniert und den kombinierten Wert zurückgibt.
3. Schreibe eine Methode `IsWeekend(Day d)`, die `true` zurückgibt, wenn `d` das Flag `Weekend` enthält, und sonst `false`.

> Tipp: Enums sind Werttypen, die eine Menge benannter Konstanten des zugrunde liegenden integralen Typs darstellen【127849984746380†L334-L349】. Du kannst mit dem `[Flags]`‑Attribut mehrere Optionen zu einer Kombination verknüpfen【127849984746380†L438-L449】.
