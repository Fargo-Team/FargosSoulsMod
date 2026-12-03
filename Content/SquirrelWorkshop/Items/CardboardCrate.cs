
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.GameContent.ItemDropRules;
using FargowiltasSouls.Content.Items;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Items;

public class CardboardCrate : SoulsItem
{
    public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.CardboardCrate.KEY;
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 5;
        ItemID.Sets.IsFishingCrate[Type] = true;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<CardboardCrateTile>());
        Item.width = Item.height = 32;
    }

    public override bool CanRightClick() => true;

    public override void ModifyItemLoot(ItemLoot itemLoot)
    {
        int[] primaryLoot = [..SquirrelWorkshopGenSystem.PrimaryLoot, ..SquirrelWorkshopGenSystem.SecondaryLoot];
        itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, primaryLoot));

        itemLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 4, 5, 13));
    }
}

public class CardboardCrateTile : ModTile
{
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.CardboardCrateTile.KEY;
    public override void SetStaticDefaults()
    {
        Main.tileSolidTop[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileTable[Type] = true;
        Main.tileLavaDeath[Type] = true;
        Main.tileWaterDeath[Type] = false;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.addTile(Type);
        LocalizedText text = Language.GetText("Mods.FargowiltasSouls.Items.CardboardCrate.DisplayName");
        AddMapEntry(Color.Tan, text);
    }
}

public class HeavyDutyCardboardCrate : SoulsItem
{
    public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.HeavyDutyCardboardCrate.KEY;
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 5;
        ItemID.Sets.IsFishingCrate[Type] = true;
        ItemID.Sets.IsFishingCrateHardmode[Type] = true;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<CardboardCrate>();
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<HeavyDutyCardboardCrateTile>());
        Item.width = Item.height = 32;
    }

    public override bool CanRightClick() => true;

    public override void ModifyItemLoot(ItemLoot itemLoot)
    {
        int[] primaryLoot = [..SquirrelWorkshopGenSystem.PrimaryLoot, ..SquirrelWorkshopGenSystem.SecondaryLoot];
        itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, primaryLoot));

        itemLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 4, 5, 13));
    }
}

public class HeavyDutyCardboardCrateTile : ModTile
{
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.HeavyDutyCardboardCrateTile.KEY;
    public override void SetStaticDefaults()
    {
        Main.tileSolidTop[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileTable[Type] = true;
        Main.tileLavaDeath[Type] = true;
        Main.tileWaterDeath[Type] = false;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.addTile(Type);
        LocalizedText text = Language.GetText("Mods.FargowiltasSouls.Items.HeavyDutyCardboardCrate.DisplayName");
        AddMapEntry(Color.Tan, text);
    }
}

public class WorkshopCratePlayer : ModPlayer
{
    public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
    {
        if (attempt.crate)
        {
            if (attempt.rare)
            {
                if (ModContent.GetInstance<SquirrelWorkshopBiome>().IsBiomeActive(Main.LocalPlayer))
                    itemDrop = Main.hardMode ? ModContent.ItemType<HeavyDutyCardboardCrate>() : ModContent.ItemType<CardboardCrate>();  
            }
        }
    }
}