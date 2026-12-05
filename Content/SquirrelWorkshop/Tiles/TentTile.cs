using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Terraria.GameContent.Drawing.TileDrawing;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class Tent : SoulsItem
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.Tent.KEY;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TentTile>());
            Item.width = 30;
            Item.height = 22;
            Item.maxStack = Terraria.Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Sail, 20)
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
    public class TentTile : ModTile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileTable[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.DrawTileInSolidLayer[Type] = true;

            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Width = 23;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateWidth = 370;
            TileObjectData.newTile.CoordinateHeights = [152];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(12, 0);
            TileObjectData.newTile.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.newTile.AnchorRight = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.newTile.AnchorInvalidTiles = [
                ModContent.TileType<TentTile>()
                ];

            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new(248, 240, 184), name);

        }
        #region drawing
        public static void DrawBack(int i, int j)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            spriteBatch.Draw(
                FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile.Asset.Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                new Rectangle(0, 0, 370, 152),
                Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
        }
        public override bool PreDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, ref Rectangle frame, ref Vector2 position, ref Color color, bool validPlacement, ref SpriteEffects spriteEffects)
        {
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (frame.X / 18 == 0)
            {
                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    frame,
                    color, 0f, default, 1f, spriteEffects, 0f);

                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Wood.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    frame,
                    color, 0f, default, 1f, spriteEffects, 0f);

                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Front.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    frame,
                    color, 0f, default, 1f, spriteEffects, 0f);
            }
            return false;
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileCounterType.CustomSolid);

            if (!TileDrawing.IsVisible(tile))
            {
                return false;
            }

            float screencenterX = Main.screenPosition.X + Main.screenWidth / 2;
            int partFrameX = tile.TileFrameX / 370;

            bool PlayerLeft = partFrameX == 0;
            bool PlayerCenter = partFrameX == 22 && i >= screencenterX / 16;
            bool PlayerRight = partFrameX == 22 && i <= screencenterX / 16;

            if (PlayerLeft)
            {
                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Wood.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }

            if (PlayerCenter)
            {
                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Wood.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X - 352, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }

            if (PlayerRight)
            {
                spriteBatch.Draw(
                    FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Wood.Asset.Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X - 352, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }
            return false;
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            float screencenterX = Main.screenPosition.X + Main.screenWidth / 2;
            int partFrameX = tile.TileFrameX / 370;

            bool PlayerLeft = partFrameX == 0;
            bool PlayerCenter = partFrameX == 22 && i >= screencenterX / 16;
            bool PlayerRight = partFrameX == 22 && i <= screencenterX / 16;

            if (PlayerLeft)
            {
                spriteBatch.Draw(
                FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Front.Asset.Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76),
                new Rectangle(0, 0, 370, 152),
                Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }

            if (PlayerCenter)
            {
                spriteBatch.Draw(
                FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Front.Asset.Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X - 352, j * 16 - (int)Main.screenPosition.Y - 76),
                new Rectangle(0, 0, 370, 152),
                Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }

            if (PlayerRight)
            {
                spriteBatch.Draw(
                FargoTexture.Content.SquirrelWorkshop.Tiles.TentTile_Front.Asset.Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X - 352, j * 16 - (int)Main.screenPosition.Y - 76),
                new Rectangle(0, 0, 370, 152),
                Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }
        }
        #endregion

        public override bool Slope(int i, int j)
        {
            return false;
        }

    }

}
