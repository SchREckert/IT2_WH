# Aufgabe – Dictionary

In dieser Aufgabe arbeitest du mit dem generischen `Dictionary<TKey,TValue>` und übst grundlegende Operationen wie Hinzufügen, Aktualisieren und Abfragen.

## Teil 1: Initialisieren

Erstelle in der statischen Klasse `DictionaryTasks` eine Methode `CreateSampleDictionary()`, die ein neues `Dictionary<string, double>` mit mindestens drei Einträgen zurückgibt. Wähle frei fiktive Produktnamen als Schlüssel und Preise als Werte.

## Teil 2: Preis abfragen

Implementiere eine Methode `GetPrice(Dictionary<string,double> products, string productName)`, die den Preis zu einem gegebenen Produktnamen zurückgibt. Wenn das Produkt nicht vorhanden ist, soll `-1.0` zurückgegeben werden.

## Teil 3: Hinzufügen oder Aktualisieren

Schreibe die Methode `AddOrUpdateProduct(Dictionary<string,double> products, string productName, double price)`, die einen Eintrag mit dem angegebenen Namen und Preis zur Dictionary hinzufügt oder – falls der Schlüssel bereits vorhanden ist – den Preis aktualisiert.

## Teil 4: Gesamtkosten berechnen

Ergänze die Methode `TotalCost(Dictionary<string,double> products)`, die die Summe aller Preise berechnet und zurückgibt.

> Ein Dictionary stellt eine Abbildung von Schlüsseln auf Werte dar. Jeder Schlüssel muss eindeutig sein; über den Schlüssel greifst du schnell auf den zugehörigen Wert zu. Dictionaries eignen sich für schnelle Nachschlageoperationen.
