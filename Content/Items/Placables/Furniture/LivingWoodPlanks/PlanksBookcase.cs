using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksBookcase : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksBookcaseTile>(), Item.placeStyle);
        }
        public override void HoldItem(Player player)
        {
            Item.placeStyle = Player.FlexibleWandCycleOffset.ModulusPositive(2);
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient<Materials.LivingWoodPlanks>(20)
                .AddIngredient(ItemID.Book, 10)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }

    public class PlanksBookcaseTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);

        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;

            DustType = DustID.WoodFurniture;
            AdjTiles = [TileID.Bookcases];

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
            TileObjectData.newTile.StyleHorizontal = false;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);

            RegisterItemDrop(ModContent.ItemType<PlanksBookcase>());
            AddMapEntry(new Color(191, 142, 111), Language.GetText("ItemName.Bookcase"));
        }
    }
}
