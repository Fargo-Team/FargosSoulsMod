using System;
using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public abstract class AdvisorEntry : ModType, ILocalizedModType, IComparable<AdvisorEntry>
    {
        public virtual string LocalizationCategory => "AdvisorEntries";
        public virtual LocalizedText EntryName => this.GetLocalization(nameof(EntryName), PrettyPrintName);
        public virtual LocalizedText DeviTip => this.GetLocalization(nameof(DeviTip), () => "");
        public virtual LocalizedText SummonMethod => this.GetLocalization(nameof(SummonMethod), () => "");
        public virtual int HeadVariant => 0;
        public virtual bool CombatOnly => false;

        protected sealed override void Register()
        {
            ModTypeLookup<AdvisorEntry>.Register(this);
            AdvisorEntryManager.Add(this);
        }

        public sealed override void SetupContent()
        {
            _ = EntryName;
            _ = DeviTip;
            _ = SummonMethod;
            SetStaticDefaults();
            CategoryHandler();
        }

        #region Public Members
        /// <summary>
        /// The type corresponding to the npc of this entry.
        /// </summary>
        public abstract int NPCType { get; }

        /// <summary>
        /// Determines where this entry should be placed compared to other entries. <para/>
        /// Entries are sorted in increasing order, so the entry of lowest priority will be first.
        /// </summary>
        public abstract float Priority { get; }

        public int[] AltNPCTypes { get; internal set; } = [];


        /// <summary>
        /// Set to override the localization path used for this entry's summon information. Useful to use an entry's corresponding boss checklist info.
        /// </summary>
        public string? OverrideSummonMethodText { get; internal set; } = null;

        /// <summary>
        /// The index of this entry in the sorted entry list of <see cref="AdvisorEntryManager"/>.
        /// </summary>
        public int SortedIndex { get; internal set; }

        /// <summary>
        /// If true, this entry will only unlock if its downed or unlock condition is met.
        /// </summary>
        public bool ForceUnlockCondition { get; internal set; } = false;
        #endregion

        public int CompareTo(AdvisorEntry? other)
        {
            if (other != null)
            {
                return Priority.CompareTo(other.Priority);
            }
            return -1;
        }

        /// <summary>
        /// Returns the <see cref="AdvisorPriorityID"/> with the given name, or -1 if it is not found.
        /// </summary>
        public static int PriorityID(string name) => AdvisorPriorityID.GetID(name);


        /// <summary>
        /// Indicates whether the boss of the given entry has been defeated. <para/> 
        /// The entry will also be unlocked whenever this is true.
        /// </summary>
        public abstract bool IsDowned();

        /// <summary>
        /// Indicates when this entry should normally unlock.
        /// </summary>
        public abstract bool UnlockCondition();

        /// <summary>
        /// Whether this entry should be unlocked or not
        /// </summary>
        public bool IsUnlocked()
        {
            if (IsDowned())
                return true;

            if (!ForceUnlockCondition)
            {
                if (AdvisorEntryManager.IsBelowHighestEntry(Priority))
                    return true;

                var prevEntry = AdvisorEntryManager.GetNextLowestEntry(this);
                if (prevEntry != null && prevEntry.IsDowned())
                    return true;

            }

            return UnlockCondition();
        }

        public string GetEntryNameText()
        {
            if (IsUnlocked())
                return $"{EntryName.Value}";
            return "???";
        }

        #region Accessories
        private bool _init = false;
        private void CategoryHandler()
        {
            InitializeCategories();
            SetupCategories();
        }

        private void InitializeCategories()
        {
            foreach (var c in AdvisorCategoryManager.GetCategoryNames())
            {
                _categoryAccs.Add(c, []);
            }
            _init = true;
        }

        private Dictionary<string, List<AccessoryEntry>> _categoryAccs = new();
        public IReadOnlyDictionary<string, List<AccessoryEntry>> AccessoryCategories => _categoryAccs;

        /// <summary>
        /// Adds the list of accessory types to the given accessory category. <para/>
        /// This should not be called outside of <see cref="SetupCategories"/>
        /// </summary>
        /// <param name="categoryId"></param>
        /// <param name="accessories"></param>
        internal void AddAccessoriesToCategory(string categoryId, List<AccessoryEntry> accessories)
        {
            if (!_init) return;
            if (_categoryAccs.TryGetValue(categoryId, out var accs))
            {
                foreach (var acc in accessories)
                {
                    accs.Add(acc);
                }
            }
        }

        /// <summary>
        /// Attempts to remove an accessory from a given category. <para/>
        /// Returns true if the accessory was successfully removed, false otherwise.
        /// </summary>
        /// <param name="categoryId"></param>
        /// <param name="accessory"></param>
        /// <returns></returns>
        internal bool TryRemoveCategoryAccessory(string categoryId, int accessory)
        {
            if (!_init) return false;
            if (_categoryAccs.TryGetValue(categoryId, out var accs))
            {
                foreach (var accessoryEntry in accs)
                {
                    int i = accessoryEntry.Accessories.IndexOf(accessory);
                    if (i != -1)
                    {
                        accessoryEntry.Accessories.RemoveAt(i);
                        return true;
                    }
                }
                
            }
            return false;
        }

        public IReadOnlyList<string> GetCategoryNames() => [.. _categoryAccs.Keys];

        /// <summary>
        /// Allows you to modify this entry's accessory categories. <para/>
        /// Use <see cref="AddAccessoriesToCategory(string, List{AccessoryEntry})"/> to add accessories.<para/>
        /// </summary>
        public virtual void SetupCategories() { }

        /// <summary>
        /// Allows modifying accessory recommendations before advisor UI opens.
        /// </summary>
        /// <param name="accessories"> The dictionary that will be displayed on advisor entries.<br/>Any changes are disposed on reopening advisor and then are reapplied as this is a copy of the original.</param>
        public virtual void ModifyAccessoryList(string category, List<AccessoryEntry> accessories) { }
        #endregion
    }


}
