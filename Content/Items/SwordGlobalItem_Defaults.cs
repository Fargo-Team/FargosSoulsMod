using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items;

public class SwordGlobalItem_Defaults : ModSystem
{
    #region SwordSlashOptions & backend
    public struct SwordSlashOptions(bool g, Color c) {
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

        RegisterColorForSwords(Color.Magenta, [ItemID.Starfury, ItemID.StarWrath], true);

        RegisterColorForSwords(Color.ForestGreen, [ItemID.ChlorophyteClaymore, ItemID.ChlorophyteSaber], true);

        AllCustomSlashes[ItemID.FieryGreatsword] = new(true, Color.OrangeRed);

        AllCustomSlashes[ItemID.Flymeal] = new(false, Color.DarkOliveGreen);
    }
}
