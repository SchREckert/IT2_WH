using System;
using System.Collections.Generic;

namespace Tuples
{
    /// <summary>
    /// Enthält Methoden zum Arbeiten mit Werttupeln.
    /// </summary>
    public static class TupleTasks
    {
        /// <summary>
        /// Bestimmt das Minimum und Maximum in einem Array.
        /// Wirft eine ArgumentException, wenn das Array null oder leer ist.
        /// </summary>
        /// <param name="numbers">Das zu untersuchende Array.</param>
        /// <returns>Ein Tupel mit dem kleinsten und größten Wert.</returns>
        public static (int min, int max) MinMax(int[] numbers)
        {
            // TODO: Implementieren Sie diese Methode entsprechend der Aufgabenstellung.
            throw new NotImplementedException();
        }

        /// <summary>
        /// Berechnet die Summe und den Durchschnitt einer Liste.
        /// Gibt (0, 0.0) zurück, wenn die Liste null oder leer ist.
        /// </summary>
        /// <param name="numbers">Die Zahlenliste.</param>
        /// <returns>Ein Tupel bestehend aus Summe und Durchschnitt.</returns>
        public static (int sum, double average) SumAndAverage(List<int> numbers)
        {
            // TODO: Implementieren Sie diese Methode entsprechend der Aufgabenstellung.
            throw new NotImplementedException();
        }
    }
}