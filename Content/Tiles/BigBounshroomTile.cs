using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles
{
    public class BigBounshroomTile : ModTile
    {
        private const int FrameXSize = 54;
        private const int FrameYSize = 54;
        private float StretchTimer;
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NegatesFallDamage[Type] = true;
            TileID.Sets.MushroomBiome[Type] = 1;
            
            DustType = ModContent.DustType<BounshroomDust>();
            RegisterItemDrop(ModContent.ItemType<BigBounshroom>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color (102, 52, 209), name);

            //shared placement
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;

            // style
            TileObjectData.newTile.StyleMultiplier = 1; 
            TileObjectData.newTile.RandomStyleRange = 3; 
            TileObjectData.newTile.StyleWrapLimit = 3;

            //bottom
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 2);
            TileObjectData.newAlternate.DrawYOffset = 2;
            TileObjectData.newAlternate.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addAlternate(0);

            //top
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 0);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidBottom, TileObjectData.newTile.Width, 0);
            TileObjectData.addAlternate(3);

            //top platform
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 0);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.SolidBottom | AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(3);

            //left
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 1);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.addAlternate(6);

            //right
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(2, 1);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.newAlternate.AnchorRight = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.addAlternate(9);

            TileObjectData.addTile(Type);
        }

        private static int TileModuloY (int inputx = 0, int inputy = 0)
        {
            int i = inputx;
            int j = inputy;
            Tile tile = Main.tile[i, j];
            var FrameY = tile.TileFrameY;
            var ModuloY = FrameY % FrameYSize; // we are doing the remainder, this represents the 3 tiles that make up the upsidedown frame
            var TModuloY = ModuloY / 18; //18 is the tile size, so now we can pick out the individual tiles (the tile index, 0,1,2)
            return (inputy - TModuloY);
        }

        private static int TileModuloX(int inputx = 0, int inputy = 0)
        {
            int i = inputx;
            int j = inputy;
            Tile tile = Main.tile[i, j];
            var FrameX = tile.TileFrameX;
            var ModuloX = FrameX % FrameXSize;
            var TModuloX = ModuloX / 18;
            return (inputx - TModuloX);
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Tile tile = Main.tile[i, j];
            var FrameY = tile.TileFrameY;
            var DividedY = FrameY / FrameYSize;

            if (!WorldGen.SolidTileAllowBottomSlope(i, TileModuloY(i, j) + 3) && DividedY == 0
                || !WorldGen.SolidTileAllowTopSlope(i, TileModuloY(i, j) - 1) && DividedY == 1
                || !WorldGen.SolidTileAllowLeftSlope(TileModuloX(i, j) - 1, j) && DividedY == 2
                || !WorldGen.SolidTileAllowRightSlope(TileModuloX(i, j) + 3, j) && DividedY == 3)
            {
                WorldGen.KillTile(i,j);
            }

            return true;
        }
        public override bool CanPlace(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            if (WorldGen.SolidTileAllowLeftSlope(i - 1, j) 
                || WorldGen.SolidTileAllowRightSlope(i + 1, j)
                || WorldGen.SolidTileAllowTopSlope(i, j - 1)
                || WorldGen.SolidTileAllowBottomSlope(i, j + 1))
            {
                return true;
            }
          
            if (WorldGen.IsBelowANonHammeredPlatform(i, j)
                || WorldGen.IsBelowANonHammeredPlatform(i, j + 2))
            {
                return true;
            }

            if (WorldGen.TileType(i - 1, j) == TileID.PlanterBox
                || WorldGen.TileType(i + 1, j) == TileID.PlanterBox
                || WorldGen.TileType(i, j - 1) == TileID.PlanterBox
                || WorldGen.TileType(i, j + 1) == TileID.PlanterBox)
            {
                return true;
            }
            return false;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 2 : 3;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
  
                r = 0.467f * 0.75f;
                g = 0.255f * 0.75f;
                b = 0.784f * 0.75f;
        }

        // private bool stop = false;

       /* public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (StretchTimer < 2 && stop == false)
            {
                StretchTimer += 0.1f;

            }
            if (StretchTimer >= 2)
            {
                stop = true;
            }
            if (StretchTimer > 1 && stop)
            {
                StretchTimer -= 0.1f;
            }
        }
       */

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            short tileFrameX = tile.TileFrameX;
            short tileFrameY = tile.TileFrameY;
            var DividedY = tileFrameY / FrameYSize;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (!TileDrawing.IsVisible(tile))
            {
                return false;
            }

            //float stretch = StretchTimer;

           // Vector2 scaleY = new Vector2(1f, stretch);
            //Vector2 scaleX = new Vector2(stretch, 1f);
            var offsetY = 0;

            switch (DividedY)
            {
                case 0: //bottom
                    if (WorldGen.SolidTile(TileModuloX(i,j), TileModuloY(i, j) + 3))
                    {
                        offsetY += 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
                    break;
                case 1: // top
                    if (WorldGen.IsBelowANonHammeredPlatform(TileModuloX(i, j), TileModuloY(i, j)))
                    {
                        offsetY -= 10;
                    }
                    else if (WorldGen.SolidTile(i, TileModuloY(i, j) - 1))
                    {
                        offsetY -= 2;
                    }
                    Tile Tileplanter = Main.tile[TileModuloX(i, j), TileModuloY(i, j) - 1];
                    if (Tileplanter.TileType == TileID.PlanterBox)
                    {
                        offsetY -= 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
                    break;
                case 2: //left
                    if (WorldGen.SolidTile(TileModuloX(i, j) - 1, TileModuloY(i, j)))
                    {
                        offsetY -= 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
                    break;
                case 3: // right
                    if (WorldGen.SolidTile(TileModuloX(i, j) + 3, TileModuloY(i, j)))
                    {
                        offsetY += 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);
                    break;
            }
            return false;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            short tileFrameX = tile.TileFrameX;
            short tileFrameY = tile.TileFrameY;
            var DividedY = tileFrameY / FrameYSize; // divide frameY by 54
            /* each tile is 54, we know which orientation is which depending on if when you divide it, 
            it lands on 0, 1, or 2, or 3, which is our 4 orientations. this is because it divides it and truncates it */
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (!TileDrawing.IsVisible(tile))
            {
                return;
            }

            var offsetY = 0;

            switch (DividedY)
            {
                case 0:
                    if (WorldGen.SolidTile(TileModuloX(i, j), TileModuloY(i, j) + 3))
                    {
                        offsetY = 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    break;
                case 1:
                    if (WorldGen.IsBelowANonHammeredPlatform(TileModuloX(i, j), TileModuloY(i, j)))
                    {
                        offsetY = -10;
                    }
                    else if (WorldGen.SolidTile(i, TileModuloY(i, j) - 1))
                    {
                        offsetY = -2;
                    }
                    Tile Tileplanter = Main.tile[TileModuloX(i, j), TileModuloY(i, j) - 1];
                    if (Tileplanter.TileType == TileID.PlanterBox)
                    {
                        offsetY = -2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    break;
                case 2:
                    if (WorldGen.SolidTile(TileModuloX(i, j) - 1, TileModuloY(i, j)))
                    {
                        offsetY = -2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    break;
                case 3:
                    if (WorldGen.SolidTile(TileModuloX(i, j) + 3, TileModuloY(i, j)))
                    {
                        offsetY = 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    break;

            }

        }
        public override bool SwitchTiles(int i, int j, Entity entity, Vector2 position, int width, int height, Vector2 oldPosition, int objType)
        {
            if (entity is Projectile _)
                return false;
            Tile tile = Main.tile[i, j];
            var tileCoordinates = new Rectangle(i * 16, j * 16, 16, 16);
            var oldPlayerHitbox = new Rectangle((int)oldPosition.X, (int)oldPosition.Y, width, height);
            var playerHitbox = new Rectangle((int)position.X, (int)position.Y, width, height);
            var nextHitbox = new Rectangle((int)(position.X + entity.velocity.X), (int)(position.Y + entity.velocity.Y), width, height);
            if (!tileCoordinates.Intersects(playerHitbox) && tileCoordinates.Intersects(nextHitbox))
            {
                bool left = oldPlayerHitbox.Right < tileCoordinates.Left;
                bool right = oldPlayerHitbox.Left > tileCoordinates.Right;
                bool above = oldPlayerHitbox.Bottom < tileCoordinates.Top;
                bool below = oldPlayerHitbox.Top > tileCoordinates.Bottom;
                bool allowed = (tile.TileFrameY / FrameYSize) switch // 0 1 2 3 floor roof left right
                {
                    0 => above,
                    1 => below,
                    2 => right,
                    3 => left,
                    _ => false // never happens
                };
                if (!allowed)
                    return false;

                bool side = left || right;
                bool top = above || below;
                float mult = 1.2f;
                if (entity is NPC npc)
                    mult *= npc.knockBackResist;
                if (mult <= 0)
                    return false;
                if (side && !top)
                {
                    entity.velocity.X *= -mult;
                    if (Math.Abs(entity.velocity.X) < 3)
                        entity.velocity.X *= 0;
                    SoundEngine.PlaySound(SoundID.Item56, entity.position);
                    //StretchTimer = 0.5f;
                   // stop = false;
                    if (oldPlayerHitbox.Right < tileCoordinates.Left)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position + Vector2.UnitX * entity.width, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (oldPlayerHitbox.Left > tileCoordinates.Right)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    return true;
                }
                if (top && !side)
                {
                    if (entity is Player player)
                    {
                        if (oldPlayerHitbox.Bottom < tileCoordinates.Top && player.controlJump) // above and jumping
                            mult = 1.2f;

                    }
                    entity.velocity.Y *= -mult;
                    if (Math.Abs(entity.velocity.Y) < 3)
                        entity.velocity.Y *= 0;
                    SoundEngine.PlaySound(SoundID.Item56, entity.position);
                    //StretchTimer = 0.5f;
                    //stop = false;
                    if (oldPlayerHitbox.Bottom < tileCoordinates.Top)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position + Vector2.UnitY * entity.height, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (oldPlayerHitbox.Top > tileCoordinates.Bottom)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    return true;
                }
            }
            return false;
        }
    }
}
