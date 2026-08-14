using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items;

public class SwordGlobalItem_Defaults : ModSystem
{
    #region SwordSlashOptions & backend
    public struct SwordSlashOptions(bool g, Color c)
    {
        public bool Glow = g;
        public Color? Color = c;
    }
    public static SwordSlashOptions[] AllCustomSlashes = [];
    public static void RegisterColorForSwords(Color color, List<int> itemIDs, bool glow = false)
    {
        foreach (int id in itemIDs)
        {
            AllCustomSlashes[id] = new(glow, color);
        }
    }
    #endregion

    public override void PostSetupContent()
    {
        AllCustomSlashes = new SwordSlashOptions[ItemLoader.ItemCount];

        RegisterColorForSwords(Color.Red, [ItemID.RedPhaseblade, ItemID.RedPhasesaber], true);
        RegisterColorForSwords(Color.Orange, [ItemID.OrangePhaseblade, ItemID.OrangePhasesaber], true);
        RegisterColorForSwords(Color.Yellow, [ItemID.YellowPhaseblade, ItemID.YellowPhasesaber], true);
        RegisterColorForSwords(Color.LimeGreen, [ItemID.GreenPhaseblade, ItemID.GreenPhasesaber], true);
        RegisterColorForSwords(Color.Blue, [ItemID.BluePhaseblade, ItemID.BluePhasesaber], true);
        RegisterColorForSwords(Color.Purple, [ItemID.PurplePhaseblade, ItemID.PurplePhasesaber], true);
        RegisterColorForSwords(Color.White, [ItemID.WhitePhaseblade, ItemID.WhitePhasesaber], true);

        // magic swords
        RegisterColorForSwords(new Color(69, 96, 233), [ItemID.EnchantedSword], true);
        RegisterColorForSwords(Color.Teal, [ItemID.IceBlade, ItemID.Frostbrand, ItemID.IceSickle], true);
        RegisterColorForSwords(Color.Magenta, [ItemID.Starfury, ItemID.StarWrath], true);
        RegisterColorForSwords(Color.Yellow, [ItemID.BeamSword], true);
        RegisterColorForSwords(Color.Purple, [ItemID.DD2SquireDemonSword], true); // brand of the inferno
        RegisterColorForSwords(Color.Yellow, [ItemID.ChristmasTreeSword], true);
        RegisterColorForSwords(Color.Red, [ItemID.DD2SquireBetsySword]); // flying dragon
        RegisterColorForSwords(Color.Pink, [ItemID.Meowmere], true);

        RegisterColorForSwords(Color.Yellow, [ItemID.Bladetongue], true);
        RegisterColorForSwords(Color.IndianRed, [ItemID.CandyCaneSword]);
        RegisterColorForSwords(Color.Purple, [ItemID.BeeKeeper]);

        // nights edge line
        RegisterColorForSwords(Color.DarkGreen, [ItemID.BladeofGrass], true);
        RegisterColorForSwords(Color.DarkRed, [ItemID.BloodButcherer], true);
        RegisterColorForSwords(Color.Purple, [ItemID.LightsBane], true);
        RegisterColorForSwords(Color.DarkBlue, [ItemID.Muramasa], true);
        RegisterColorForSwords(Color.OrangeRed, [ItemID.FieryGreatsword], true);

        RegisterColorForSwords(Color.ForestGreen, [ItemID.ChlorophyteClaymore, ItemID.ChlorophyteSaber], true);

        // misc
        RegisterColorForSwords(Color.Purple, [ItemID.TentacleSpike, ItemID.PurpleClubberfish]);
        RegisterColorForSwords(Color.Purple, [ItemID.DeathSickle], true);
        RegisterColorForSwords(new Color(233, 174, 78), [ItemID.AntlionClaw]); // mandible blade
        RegisterColorForSwords(new Color(178, 102, 124), [ItemID.HamBat]);
        RegisterColorForSwords(new Color(110, 102, 94), [ItemID.BatBat]);
        RegisterColorForSwords(Color.Green, [ItemID.Seedler], true);
        RegisterColorForSwords(new Color(151, 155, 100), [ItemID.ZombieArm]);
        RegisterColorForSwords(Color.DarkOliveGreen, [ItemID.Flymeal]);
    }
}
