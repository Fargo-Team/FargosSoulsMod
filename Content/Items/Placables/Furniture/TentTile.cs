using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Reflection;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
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
            // Terraria.On_Collision.TileCollision += NotActuallySolid;
            //Terraria.On_Collision.StepUp += FallThrough;
        }

        private void FallThrough(On_Collision.orig_StepUp orig, ref Vector2 position, ref Vector2 velocity, int width, int height, ref float stepSpeed, ref float gfxOffY, int gravDir, bool holdsMatching, int specialChecksMode)
        {
            Rectangle hitbox = new((int)position.X / 16, (int)position.Y / 16, width / 16, height / 16);
            hitbox.Inflate(1, 1);

            int startX = hitbox.Left;
            int endX = hitbox.Right;
            int startY = hitbox.Top;
            int endY = hitbox.Bottom;

            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Tile tile = Main.tile[x, y];
                    bool Tenttile = tile.TileType == ModContent.TileType<TentTile>();

                    if (tile.HasTile && !Main.tileSolid[tile.TileType] || Tenttile)
                    {
                        return;
                    }

                }
            }

            orig(ref position, ref velocity, width, height, ref stepSpeed, ref gfxOffY, gravDir, holdsMatching, specialChecksMode);
        }

        private Vector2 NotActuallySolid(On_Collision.orig_TileCollision orig, Vector2 Position, Vector2 Velocity, int Width, int Height, bool fallThrough, bool fall2, int gravDir)
        {
            Rectangle hitbox = new((int)Position.X / 16, (int)Position.Y / 16, Width / 16, Height / 16);
            hitbox.Inflate(1, 1);

            int startX = hitbox.Left;
            int endX = hitbox.Right;
            int startY = hitbox.Top;
            int endY = hitbox.Bottom;

            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Tile tile = Main.tile[x, y];
                    bool Tenttile = tile.TileType == ModContent.TileType<TentTile>();

                    if (tile.HasTile && Tenttile)
                    {
                        return Velocity;
                    }

                }
            }
            return orig(Position, Velocity, Width, Height, fallThrough, fall2, gravDir);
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

    public class TentSystem : ModSystem
    {
        /*public override void PostSetupContent()
        {
            int[] tent = [ModContent.TileType<TentTile>()];
            for (int tiletype = 0; tiletype <= TileID.Count; tiletype++)
            {
                TileObjectData.GetTileData(tiletype, 0).AnchorAlternateTiles = tent;
                for (int i = 0; i < 3; ++i)
                    TileObjectData.GetTileData(tiletype, 0, i + 1).AnchorAlternateTiles = tent;
            }
        }
        */
    }
}
