# Aufgabe – Methodenüberladungen

In dieser Aufgabe lernst du, wie man Methoden überlädt, indem mehrere Versionen einer Methode mit verschiedenen Parameterlisten bereitgestellt werden.

## Teil 1: Additionen mit Überladungen

Implementiere in der statischen Klasse `OverloadingTasks` mehrere überladene Methoden `Add`, die verschieden viele oder unterschiedliche Typen von Parametern annehmen:

1. `int Add(int a, int b)`: Gibt die Summe von `a` und `b` zurück.
2. `double Add(double a, double b)`: Gibt die Summe von zwei `double`‑Werten zurück.
3. `int Add(int a, int b, int c)`: Gibt die Summe von drei Ganzzahlen zurück.

Die Methoden sollen jeweils einen Ausdruck zurückgeben und dürfen keine Konsolenausgaben enthalten.

## Teil 2: Flächenberechnung

Erstelle eine zweite Gruppe überladener Methoden `CalculateArea` zur Berechnung geometrischer Flächen:

1. `double CalculateArea(double side)`: Berechnet die Fläche eines Quadrats (Seite × Seite).
2. `double CalculateArea(double length, double width)`: Berechnet die Fläche eines Rechtecks (Länge × Breite).
3. `double CalculateArea(double radius, bool isCircle)`: Berechnet die Fläche eines Kreises (`Math.PI × radius²`), wenn `isCircle` `true` ist. Falls `isCircle` `false` ist, soll eine `ArgumentException` geworfen werden.

> Hinweis: Du kannst Methoden mit demselben Namen überladen, indem du unterschiedliche Parameterlisten definierst. Die Rückgabetypen allein genügen nicht für eine Überladung.
