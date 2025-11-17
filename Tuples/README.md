# Aufgabe – Tupel

Ziel dieser Aufgabe ist der Umgang mit Werttupeln (`(T1,T2,...)`) und benannten Tupeln.

## Teil 1: Minimum und Maximum

Implementiere in der statischen Klasse `TupleTasks` eine Methode `MinMax(int[] numbers)`, die das kleinste und größte Element eines Ganzzahlarrays bestimmt und als Tupel zurückgibt. Die Rückgabe soll ein benanntes Tupel `(int min, int max)` sein. Wenn das Array leer oder `null` ist, soll die Methode eine `ArgumentException` werfen.

## Teil 2: Summe und Durchschnitt

Schreibe die Methode `SumAndAverage(List<int> numbers)`, die die Summe und den Durchschnitt der übergebenen Liste berechnet und als `(int sum, double average)` zurückgibt. Bei einer leeren oder `null`‑Liste soll `(0, 0.0)` zurückgegeben werden.

> Das Tupel‑Feature bietet eine prägnante Syntax, um mehrere Daten‑Elemente in einer leichten Datenstruktur zu gruppieren【776445479714417†L336-L370】. Ein Tupel ist ein Werttyp mit öffentlichen Feldern – du kannst keine Methoden innerhalb des Typs definieren, aber die von .NET bereitgestellten Methoden nutzen【776445479714417†L352-L370】.
