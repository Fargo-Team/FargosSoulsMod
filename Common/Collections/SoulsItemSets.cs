using FargowiltasSouls.Content.Patreon.ParadoxWolf;
using ReLogic.Reflection;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    [ReinitializeDuringResizeArrays]
    public static class SoulsItemSets
    {
        /// <summary>
        /// If <see langword="true" /> for a given item type (<see cref="F:Terraria.Item.type" />), 
        /// then that item has a passive inventory effect and can be contained in a Box of Gizmos
        /// </summary>
        public static bool[] HasPassiveInventoryEffects = ItemID.Sets.Factory.CreateBoolSet(false, [
            ItemID.CopperWatch,
            ItemID.TinWatch,
            ItemID.SilverWatch,
            ItemID.TungstenWatch,
            ItemID.GoldWatch,
            ItemID.PlatinumWatch,
            ItemID.Compass,
            ItemID.DepthMeter,
            ItemID.GPS,
            ItemID.PDA,
            ItemID.CellPhone,
            5358,
            5359,
            5360,
            5361,
            ItemID.GoblinTech,
            ItemID.DPSMeter,
            ItemID.MetalDetector,
            ItemID.Stopwatch,
            ItemID.LifeformAnalyzer,
            ItemID.FishermansGuide,
            ItemID.WeatherRadio,
            ItemID.Sextant,
            ItemID.Radar,
            ItemID.TallyCounter,
            ItemID.FishFinder,
            ItemID.REK,
            ItemID.MechanicalLens,
            ItemID.WireKite,
            ItemID.LaserRuler,
            ItemID.PaintSprayer,
            ItemID.ArchitectGizmoPack,
            ItemID.HandOfCreation,
            ItemID.ActuationAccessory,
            ItemID.EncumberingStone,
            ItemID.UncumberingStone, // encumbering stone inactive
            ItemID.DontHurtCrittersBook,
            ItemID.DontHurtCrittersBookInactive,
            ItemID.DontHurtComboBook,
            ItemID.DontHurtComboBookInactive,
            ItemID.DontHurtNatureBook,
            ItemID.DontHurtNatureBookInactive,
            ItemID.LucyTheAxe
        ]);

        public static bool[] UsesBroadswordRework = ItemID.Sets.Factory.CreateNamedSet("UsesBroadSwordRework").RegisterBoolSet();

        public static bool[] AllowedSoulItemExceptions = ItemID.Sets.Factory.CreateBoolSet(false, [
            ModContent.ItemType<ParadoxWolfSoul>(),
                ItemID.RareEnchantment,
                ItemID.SoulofLight,
                ItemID.SoulofNight,
                ItemID.SoulofFlight,
                ItemID.SoulofFright,
                ItemID.SoulofSight,
                ItemID.SoulofMight,
                ItemID.SoulBottleFlight,
                ItemID.SoulBottleFright,
                ItemID.SoulBottleLight,
                ItemID.SoulBottleMight,
                ItemID.SoulBottleNight,
                ItemID.SoulBottleSight
        ]);
        public static List<int>[] MaterialOfImportantItem = ItemID.Sets.Factory.CreateCustomSet<List<int>>(null);
    }
}
