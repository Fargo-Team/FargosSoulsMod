using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class AcornSign : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.AcornSign.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AcornSignTile>(), Item.placeStyle);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Planks>(), 16)
                .AddRecipeGroup(RecipeGroupID.IronBar, 8)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }

    public class AcornSignTile : ModTile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.AcornSignTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileWaterDeath[Type] = false;
            Main.tileNoAttach[Type] = true;

            DustType = DustID.WoodFurniture;

            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.MultiTileSway[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.Origin = new(2, 2);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidBottom | AnchorType.SolidSide | AnchorType.PlanterBox, TileObjectData.newTile.Width - 4, 2);
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16, 16, 16];
            TileObjectData.newTile.DrawYOffset = -2;

            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform, TileObjectData.newTile.Width - 4, 2);
            TileObjectData.newAlternate.DrawYOffset = -12;
            TileObjectData.addAlternate(0);

            TileObjectData.addTile(Type);

            RegisterItemDrop(ModContent.ItemType<AcornSign>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(140, 130, 116), name);
        }

        
        public override void AdjustMultiTileVineParameters(int i, int j, ref float? overrideWindCycle, ref float windPushPowerX, ref float windPushPowerY, ref bool dontRotateTopTiles, ref float totalWindMultiplier, ref Texture2D glowTexture, ref Color glowColor)
        {
            overrideWindCycle = 1f;
            windPushPowerY = 0;

            totalWindMultiplier *= 0.15f;
        }
        

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY += 2;
            return;
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {   
            Tile tile = Main.tile[i, j];
            if (TileObjectData.IsTopLeft(tile))
                Main.instance.TilesRenderer.AddSpecialPoint(i, j, Terraria.GameContent.Drawing.TileDrawing.TileCounterType.MultiTileVine);
            return false;
        }
    }

    public class AcornSignDetour : ModSystem
    {
        public override void Load()
        {
            On_TileDrawing.DrawMultiTileVinesInWind += OffsetAcornSignGodDamnIt;
        }

        // swaying tiles don't take into account DrawOffsetY... curse you relogic...
        private void OffsetAcornSignGodDamnIt(On_TileDrawing.orig_DrawMultiTileVinesInWind orig, TileDrawing self, Vector2 screenPosition, Vector2 offSet, int topLeftX, int topLeftY, int sizeX, int sizeY)
        {
            if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<AcornSignTile>())
            {
                if (WorldGen.IsBelowANonHammeredPlatform(topLeftX + 2, topLeftY))
                {
                    offSet.Y = -12;
                }
            }
            orig(self, screenPosition, offSet, topLeftX, topLeftY, sizeX, sizeY);
        }
    }
}
