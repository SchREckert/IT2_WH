using System;

namespace Enums
{
    /// <summary>
    /// Enthält Aufgabenmethoden zu Aufzählungstypen und Bit‑Flags.
    /// </summary>
    public static class EnumTasks
    {
        /// <summary>
        /// Gibt den Preis für eine bestimmte Kaffeegröße zurück.
        /// Der Preis ist in Euro angegeben.
        /// </summary>
        /// <param name="size">Die Kaffeegröße.</param>
        /// <returns>Der Preis in Euro.</returns>
        public static double GetCoffeePrice(CoffeeSize size)
        {
            // TODO: Implementieren Sie diese Methode gemäß der Aufgabenstellung.
            throw new NotImplementedException();
        }

        /// <summary>
        /// Kombiniert zwei einzelne Tage zu einer Flag‑Kombination.
        /// </summary>
        /// <param name="d1">Der erste Tag.</param>
        /// <param name="d2">Der zweite Tag.</param>
        /// <returns>Die kombinierte Flags‑Enum.</returns>
        public static Day CombineDays(Day d1, Day d2)
        {
            // TODO: Implementieren Sie die bitweise Kombination.
            throw new NotImplementedException();
        }

        /// <summary>
        /// Prüft, ob eine angegebene Kombination das Wochenende enthält.
        /// </summary>
        /// <param name="d">Die Tageskombination.</param>
        /// <returns>true, wenn Wochenende enthalten; andernfalls false.</returns>
        public static bool IsWeekend(Day d)
        {
            // TODO: Prüfen Sie mithilfe des Flags‑Attributs auf das Wochenende.
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Aufzählung für Kaffeegrößen.
    /// </summary>
    public enum CoffeeSize
    {
        // TODO: Fügen Sie hier die Enum‑Mitglieder gemäß der Aufgabenstellung ein.
    }

    /// <summary>
    /// Flags‑Enum für Wochentage.
    /// </summary>
    [Flags]
    public enum Day
    {
        // TODO: Definieren Sie hier die Tage und das Flag "Weekend".
    }
}