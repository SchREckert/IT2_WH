# Aufgabe – Listen

In dieser Aufgabe sollst du das Arbeiten mit generischen Listen (`List<T>`) üben.

## Teil 1: Zahlenlisten erzeugen

Implementiere in der statischen Klasse `ListTasks` eine Methode `CreateNumberList(int count)`, die eine neue `List<int>` zurückgibt. Die Liste soll die Zahlen von 1 bis einschließlich `count` enthalten. Verwende eine Schleife und füge die Elemente der Liste hinzu.

## Teil 2: Durchschnitt berechnen

Schreibe die Methode `Average(List<int> numbers)`, die den Durchschnitt der Elemente berechnet und als `double` zurückgibt. Verwende eine `foreach`‑Schleife oder LINQ. Wenn die Liste leer ist, soll die Methode `0.0` zurückgeben.

## Teil 3: Gerade Zahlen filtern

Ergänze die Methode `RemoveOdd(List<int> numbers)`, die alle ungeraden Zahlen entfernt und eine neue `List<int>` mit nur geraden Zahlen zurückgibt. Achte darauf, die ursprüngliche Liste nicht zu verändern.

> Hinweis: Eine Liste ist eine stark typisierte Auflistung von Objekten, auf die per Index zugegriffen werden kann und die Methoden zum Durchsuchen, Sortieren und Modifizieren bereitstellt.
