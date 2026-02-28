using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class AdvisorEntryManager : ModSystem
    {
        private static bool finished = false;
        private static readonly List<AdvisorEntry> advisorEntries = [];
        public static IReadOnlyList<AdvisorEntry> AdvisorEntries => advisorEntries;
        public static int EntryCount => advisorEntries.Count;

        private static (int, float) highestUnlockedPriority = (0, -1); // (index, priority) of highest unlocked entry


        internal static void Add(AdvisorEntry advisorEntry)
        {
            if (finished)
                return;

            advisorEntries.Add(advisorEntry);
            return;
        }

        private void SortEntries()
        {
            advisorEntries.Sort();
            for (int i = 0; i < advisorEntries.Count; i++)
            {
                advisorEntries[i].SortedIndex = i;
            }
            highestUnlockedPriority = (advisorEntries[0].SortedIndex, advisorEntries[0].Priority);
            finished = true;
        }

        public override void PostSetupContent()
        {
            SortEntries();
        }

        /// <summary>
        /// Recalculates the index of the highest unlocked entry. <para/>
        /// Called whenever emode advisor UI is opened.
        /// </summary>
        public static void RecalculateHighestEntry()
        {
            for (int i = advisorEntries.Count - 1; i >= 0; i--)
            {
                var entry = advisorEntries[i];
                if (entry.UnlockCondition() || entry.IsDowned())
                {
                    highestUnlockedPriority = (advisorEntries[i].SortedIndex, advisorEntries[i].Priority);
                    return;
                }
            }
        }

        public static int HighestIndex => highestUnlockedPriority.Item1;

        /// <summary>
        /// Returns the highest unlocked entry.
        /// </summary>
        public static AdvisorEntry HighestUnlockedEntry() => advisorEntries[highestUnlockedPriority.Item1];

        /// <summary>
        /// Determines whether a given priotity is below that of the highest unlocked entry.
        /// </summary>
        public static bool IsBelowHighestEntry(float priority) => priority <= highestUnlockedPriority.Item2;

        /// <summary>
        /// Returns the entry at the given index, or null if none exists.
        /// </summary>
        public static AdvisorEntry GetEntryByIndex(int index) => index >= 0 && index < EntryCount ? advisorEntries[index] : null;

        /// <summary>
        /// Returns a list of all entries of equivalent priority, or an empty list if none are found.
        /// </summary>
        public static List<AdvisorEntry> GetEquivalentEntries(AdvisorEntry entry) => advisorEntries.FindAll(p => p != entry && p.Priority == entry.Priority);
    
        /// <summary>
        /// Returns the next lowest entry of the given entry, or null if none is found. <para/>
        /// Entries of the same priority are ignored unless <paramref name="includeEqualPriority"/> is set to true.
        /// </summary>
        public static AdvisorEntry? GetNextLowestEntry(AdvisorEntry entry, bool includeEqualPriority = false)
        {
            int index = entry.SortedIndex;
            if (index == 0)
                return null;
            if (includeEqualPriority)
                return advisorEntries[index - 1];

            for (int i = index; i >= 0; i--)
            {
                if (advisorEntries[i].Priority != entry.Priority)
                    return advisorEntries[i];
            }
            return null;
        }

        /// <summary>
        /// Returns the next highest entry of the given entry, or null if none is found. <para/>
        /// Entries of the same priority are ignored unless <paramref name="includeEqualPriority"/> is set to true.
        /// </summary>
        public static AdvisorEntry? GetNextHighestEntry(AdvisorEntry entry, bool includeEqualPriority = false)
        {
            int index = entry.SortedIndex;
            if (index == EntryCount - 1)
                return null;
            if (includeEqualPriority)
                return advisorEntries[index + 1];

            for (int i = index; i < EntryCount - 1; i++)
            {
                if (advisorEntries[i].Priority != entry.Priority)
                    return advisorEntries[i];
            }
            return null;
        }
    }
}
