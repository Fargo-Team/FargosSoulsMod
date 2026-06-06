using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Terraria.GameContent.Drawing.TileDrawing;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class Tent : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TentTile>());
            Item.width = 21;
            Item.height = 23;
            Item.maxStack = Terraria.Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
        }
    }
    public class TentTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture", Name);
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileBlockLight[Type] = false;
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
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.AnchorInvalidTiles = [
                ModContent.TileType<TentTile>()
                ];

            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(Color.White, name);

        }
        public override void Load()
        {
            Terraria.On_Main.DrawWalls += DrawWithWalls;
        }
        #region drawing
        private void DrawWithWalls(On_Main.orig_DrawWalls orig, Main self)
        {
            int offScreenRange = Main.offScreenRange;
            Vector2 screenPosition = Main.screenPosition;
            int screenWidth = Main.screenWidth;
            int screenHeight = Main.screenHeight;
            Vector2 vector = new Vector2(offScreenRange, offScreenRange);
            int num5 = (int)((screenPosition.X - vector.X) / 16f - 1f);
            int num6 = (int)((screenPosition.X + (float)screenWidth + vector.X) / 16f) + 2;
            int num7 = (int)((screenPosition.Y - vector.Y) / 16f - 1f);
            int num8 = (int)((screenPosition.Y + (float)screenHeight + vector.Y) / 16f) + 5;
            int num9 = offScreenRange / 16;
            int num10 = offScreenRange / 16;
            Point screenOverdrawOffset = Main.GetScreenOverdrawOffset();

            for (int i = num7 - num10 + screenOverdrawOffset.Y; i < num8 + num10 - screenOverdrawOffset.Y; i++)
            {
                for (int j = num5 - num9 + screenOverdrawOffset.X; j < num6 + num9 - screenOverdrawOffset.X; j++)
                {
                    Tile tile = Main.tile[j, i];

                    if (tile.HasTile && tile.TileType == ModContent.TileType<TentTile>())
                        if (TileObjectData.IsTopLeft(tile))
                            DrawBack(j, i);
                }
            }

            orig(self);
        }

        private void DrawBack(int i, int j)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            spriteBatch.Draw(
                ModContent.Request<Texture2D>(Texture).Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                new Rectangle(0, 0, 370, 152),
                Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
        }

        public override bool PreDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, ref Rectangle frame, ref Vector2 position, ref Color color, bool validPlacement, ref SpriteEffects spriteEffects)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (TileObjectData.IsTopLeft(tile))
            {
                spriteBatch.Draw(
                    ModContent.Request<Texture2D>(Texture).Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    color, 0f, default, 1f, spriteEffects, 0f);

                spriteBatch.Draw(
                    ModContent.Request<Texture2D>(Texture + "_Wood").Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    color, 0f, default, 1f, spriteEffects, 0f);

                spriteBatch.Draw(
                    ModContent.Request<Texture2D>(Texture + "_Front").Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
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

            if (TileObjectData.IsTopLeft(tile))
            {
                spriteBatch.Draw(
                    ModContent.Request<Texture2D>(Texture + "_Wood").Value,
                    new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76) + zero,
                    new Rectangle(0, 0, 370, 152),
                    Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }
            return false;
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (TileObjectData.IsTopLeft(tile))
            {
                spriteBatch.Draw(
               ModContent.Request<Texture2D>(Texture + "_Front").Value,
               new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y - 76),
               new Rectangle(0, 0, 370, 152),
               Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
            }
        }
        #endregion



    }
}
