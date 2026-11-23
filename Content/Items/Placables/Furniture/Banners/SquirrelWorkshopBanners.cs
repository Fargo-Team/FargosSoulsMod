using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Banners;

public class SquirrelSquireBanner : BaseBanner { protected override int TileType => ModContent.TileType<SquirrelSquireBannerTile>(); }
public class SquirrelSquireBannerTile : BaseBannerTile;

public class ChipmunkBanner : BaseBanner { protected override int TileType => ModContent.TileType<ChipmunkBannerTile>(); }
public class ChipmunkBannerTile : BaseBannerTile;

public class SquirrelBruteBanner : BaseBanner { protected override int TileType => ModContent.TileType<SquirrelBruteBannerTile>(); }
public class SquirrelBruteBannerTile : BaseBannerTile;

public class SquirrelMageBanner : BaseBanner
{
    protected override int TileType => ModContent.TileType<SquirrelMageBannerTile>();
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToPlaceableTile(TileType, Item.placeStyle);
    }

    public override void HoldItem(Player player)
    {
        Item.placeStyle = Player.FlexibleWandCycleOffset.ModulusPositive(7);
    }
}

public class SquirrelMageBannerTile : BaseBannerTile
{
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[base.Type] = true;
        Main.tileNoAttach[base.Type] = true;
        Main.tileLavaDeath[base.Type] = true;
        TileID.Sets.DisableSmartCursor[base.Type] = true;
        TileID.Sets.MultiTileSway[base.Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
        TileObjectData.newTile.Height = 3;
        TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.SolidBottom | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
        TileObjectData.newTile.DrawYOffset = -2;
        TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
        TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform, TileObjectData.newTile.Width, 0);
        TileObjectData.newAlternate.DrawYOffset = -10;
        TileObjectData.addAlternate(0);

        for (int i = 1; i <= 7; i++)
        {
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.addAlternate(0 + i);

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(1 + i);
        }

        RegisterItemDrop(ModContent.ItemType<SquirrelMageBanner>());
        TileObjectData.addTile(base.Type);
        base.DustType = -1;
        AddMapEntry(new Color(13, 88, 130), Language.GetText("MapObject.Banner"));
    }
}


