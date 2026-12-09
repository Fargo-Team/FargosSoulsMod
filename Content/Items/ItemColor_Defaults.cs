using System;
using System.Collections.Generic;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using FargowiltasSouls.Content.Items.Weapons.SwarmDrops;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items;

public class ItemColor_Defaults : ModSystem
{
    #region ItemColor & backend
    public struct ItemColor(bool shouldGlow, Color color, bool overrideShoot = false)
    {
        public bool Glow = shouldGlow;
        public Color? Color = color;
        public bool OverrideShoot = overrideShoot;
    }
    public static ItemColor[] AllColors = [];
    public static void RegisterItemColor(Color color, List<int> itemIDs, bool glow = false)
    {
        foreach (int id in itemIDs)
        {
            AllColors[id] = new(glow, color);
        }
    }
    #endregion

    public override void PostSetupContent()
    {
        AllColors = new ItemColor[ItemLoader.ItemCount];

        #region Swords
        RegisterItemColor(Color.Red, [ItemID.RedPhaseblade, ItemID.RedPhasesaber], true);
        RegisterItemColor(Color.Orange, [ItemID.OrangePhaseblade, ItemID.OrangePhasesaber], true);
        RegisterItemColor(Color.Yellow, [ItemID.YellowPhaseblade, ItemID.YellowPhasesaber], true);
        RegisterItemColor(Color.LimeGreen, [ItemID.GreenPhaseblade, ItemID.GreenPhasesaber], true);
        RegisterItemColor(Color.Blue, [ItemID.BluePhaseblade, ItemID.BluePhasesaber], true);
        RegisterItemColor(Color.Purple, [ItemID.PurplePhaseblade, ItemID.PurplePhasesaber], true);
        RegisterItemColor(Color.White, [ItemID.WhitePhaseblade, ItemID.WhitePhasesaber], true);

        // magic swords
        RegisterItemColor(new Color(69, 96, 233), [ItemID.EnchantedSword], true);
        RegisterItemColor(Color.Teal, [ItemID.IceBlade, ItemID.Frostbrand, ItemID.IceSickle], true);
        RegisterItemColor(Color.Magenta, [ItemID.Starfury, ItemID.StarWrath], true);
        RegisterItemColor(Color.Yellow, [ItemID.BeamSword], true);
        RegisterItemColor(Color.Purple, [ItemID.DD2SquireDemonSword], true); // brand of the inferno
        RegisterItemColor(Color.Yellow, [ItemID.ChristmasTreeSword], true);
        RegisterItemColor(Color.Red, [ItemID.DD2SquireBetsySword]); // flying dragon
        RegisterItemColor(Color.LightSkyBlue, [ItemID.InfluxWaver], true);
        RegisterItemColor(Color.Pink, [ItemID.Meowmere], true);

        RegisterItemColor(Color.DarkGoldenrod, [ItemID.Bladetongue], true);
        RegisterItemColor(Color.IndianRed, [ItemID.CandyCaneSword]);
        RegisterItemColor(Color.Purple, [ItemID.BeeKeeper]);
        RegisterItemColor(Color.Lerp(Color.CornflowerBlue, Color.White, 0.5f), [ItemID.Keybrand]);

        // nights edge line
        RegisterItemColor(Color.DarkGreen, [ItemID.BladeofGrass]);
        RegisterItemColor(Color.DarkMagenta, [ItemID.LightsBane], true);
        RegisterItemColor(Color.DarkRed, [ItemID.BloodButcherer]);
        RegisterItemColor(Color.DarkBlue, [ItemID.Muramasa], true);
        RegisterItemColor(Color.OrangeRed, [ItemID.FieryGreatsword], true);

        RegisterItemColor(Color.ForestGreen, [ItemID.ChlorophyteClaymore, ItemID.ChlorophyteSaber]);

        // modded items
        RegisterItemColor(Color.Tan, [ModContent.ItemType<TheBaronsTusk>()]);
        RegisterItemColor(Color.DarkBlue, [ModContent.ItemType<SlimeRain>()], true);
        RegisterItemColor(Color.Gold * 2, [ModContent.ItemType<StyxGazer>()], true);

        // misc
        RegisterItemColor(Color.ForestGreen, [ItemID.CactusSword]);
        RegisterItemColor(Color.Purple, [ItemID.TentacleSpike, ItemID.PurpleClubberfish]);
        RegisterItemColor(Color.Purple, [ItemID.DeathSickle], true);
        RegisterItemColor(new Color(233, 174, 78), [ItemID.AntlionClaw]); // mandible blade
        RegisterItemColor(new Color(178, 102, 124), [ItemID.HamBat]);
        RegisterItemColor(new Color(110, 102, 94), [ItemID.BatBat]);
        RegisterItemColor(Color.Green, [ItemID.Seedler], true);
        RegisterItemColor(new Color(151, 155, 100), [ItemID.ZombieArm]);
        RegisterItemColor(Color.DarkOliveGreen, [ItemID.Flymeal]);
        #endregion

        #region Spears

        RegisterItemColor(Color.Transparent, [ItemID.Spear, ItemID.Trident, ItemID.Swordfish, ItemID.ThunderSpear], false);

        RegisterItemColor(Color.Transparent, [ItemID.CobaltNaginata, ItemID.MythrilHalberd, ItemID.AdamantiteGlaive], false);
        RegisterItemColor(Color.Transparent, [ItemID.PalladiumPike, ItemID.OrichalcumHalberd, ItemID.TitaniumTrident], false);

        RegisterItemColor(Color.Transparent, [ItemID.MushroomSpear], false);

        RegisterItemColor(new(255, 50, 50), [ItemID.TheRottedFork], true);

        RegisterItemColor(new(194, 51, 155), [ItemID.DarkLance], true);

        RegisterItemColor(new(255, 217, 105), [ItemID.Gungnir], true);

        RegisterItemColor(Color.LimeGreen, [ItemID.ChlorophytePartisan], true);

        RegisterItemColor(Color.OrangeRed, [ItemID.ObsidianSwordfish], true);

        RegisterItemColor(new(80, 140, 255), [ItemID.NorthPole], true);

        RegisterItemColor(Color.HotPink, [ModContent.ItemType<PrismaRegalia>()], true);
        RegisterItemColor(Color.Lerp(Color.HotPink, Color.Maroon, 0.8f), [ModContent.ItemType<UmbraRegalia>()], true);

        #endregion
    }
}
