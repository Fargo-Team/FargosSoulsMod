using Fargowiltas;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Patreon.ParadoxWolf;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;
using FargowiltasSouls.Content.Items.Accessories.Expert;
using Fargowiltas.Common.Systems.Collections;

namespace FargowiltasSouls
{
    public class FargoSoulsSets : ModSystem
    {
        public class Items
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
                ItemID.DontHurtCrittersBook,
                ItemID.DontHurtComboBook,
                ItemID.DontHurtNatureBook,
                ItemID.LucyTheAxe
            ]);

            public static bool[] AllowedSoulItemExceptions;
            public static int[] MaterialOfImportantItem;
        }
        public class Projectiles
        {
            public static bool[] PierceResistImmune;
        }
        public class NPCs
        {

        }
        public class Tiles
        {
            public static bool[] CommonTiles;
        }

        public class Buffs
        {
            public static bool[] Debuffs;
        }

        public override void PostSetupContent()
        {
            #region Items
            SetFactory itemFactory = ItemID.Sets.Factory;

            Items.AllowedSoulItemExceptions = itemFactory.CreateBoolSet(false, [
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

            Items.MaterialOfImportantItem = itemFactory.CreateIntSet(0);

            List<int> sacrificePreHM = [
                // squrl
                ItemType<TreeChainsaw>(), 1,
                ItemType<AcornCannon>(), 1,
                ItemType<SnowballStaff>(), 1,
                ItemType<KamikazeSquirrelStaff>(), 1,

                // coffin
                ItemType<SisypheanFist>(), 1,
                ItemType<SpiritLongbow>(), 1,
                ItemType<GildedSceptre>(), 1,
                ItemType<EgyptianFlail>(), 1,
                ];
            List<int> sacrificeHM = [
                // brn
                ItemType<TheBaronsTusk>(), 1,
                ItemType<NavalRustrifle>(), 1,
                ItemType<RoseTintedVisor>(), 1,
                ItemType<DecrepitAirstrikeRemote>(), 1,

                // lifelight
                ItemType<EnchantedLifeblade>(), 1,
                ItemType<Lightslinger>(), 1,
                ItemType<CrystallineCongregation>(), 1,
                ItemType<KamikazePixieStaff>(), 1,
                ];
            var sacrifice = sacrificePreHM.Concat(sacrificeHM).ToList();

            for (int i = 0; i < sacrificeHM.Count; i += 2)
                FargoItemSets.HardmodeSacrifice[sacrificeHM[i]] = true;
            for (int i = 0; i < sacrifice.Count; i += 2)
                FargoItemSets.SacrificeCountDefault[sacrifice[i]] = sacrifice[i + 1];

            #endregion
            #region Projectiles
            SetFactory projectileFactory = ProjectileID.Sets.Factory;

            Projectiles.PierceResistImmune = projectileFactory.CreateBoolSet(false,
                ProjectileID.FlyingKnife,
                ProjectileID.WeatherPainShot
                );

            #endregion
            #region NPCs
            SetFactory npcFactory = NPCID.Sets.Factory;
            #endregion
            #region Tiles
            SetFactory tileFactory = TileID.Sets.Factory;

            var shovel = TileID.Sets.CanBeDugByShovel;
            var stone = TileID.Sets.Conversion.Stone;
            var sand = TileID.Sets.Conversion.Sand;
            var sandstone = TileID.Sets.Conversion.HardenedSand;
            var ice = TileID.Sets.Conversion.Ice;
            var mud = TileID.Sets.Mud;

            Tiles.CommonTiles = tileFactory.CreateBoolSet(false,
                TileID.Marble,
                TileID.Granite
            );

            for (int i = 0; i < Tiles.CommonTiles.Length; i++)
            {
                Tiles.CommonTiles[i] |= shovel[i] || stone[i] || sand[i] || sandstone[i] || ice[i] || mud[i];
            }

            #endregion
            #region Buffs
            SetFactory buffFactory = BuffID.Sets.Factory;

            Buffs.Debuffs = buffFactory.CreateBoolSet(false, [.. FargowiltasSouls.DebuffIDs]);
            #endregion
        }
    }
}
