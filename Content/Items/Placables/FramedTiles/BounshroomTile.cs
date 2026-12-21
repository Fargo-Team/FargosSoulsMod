
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.FramedTiles
{
    [LegacyName("BouncyMushroomTile")]
    public class BounshroomTile : ModTile
    {
        public override string Texture => FargoTexture.Content.Items.Placables.FramedTiles.BounshroomTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.NegatesFallDamage[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            TileID.Sets.MushroomBiome[Type] = 1;

            DustType = ModContent.DustType<BounshroomDust>();
            VanillaFallbackOnModDeletion = TileID.MushroomBlock;

            AddMapEntry(Color.MediumPurple);
        }

        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
            return false;
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 4;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
            var FrameX = tile.TileFrameX;
            var FrameY = tile.TileFrameY;

            if (FrameY == 18 && (FrameX == 18 || FrameX == 36 || FrameX == 54))
            {
                r = 0f;
                g = 0f;
                b = 0f;

            }
            else
            {
                r = 0.467f * 0.75f;
                g = 0.255f * 0.75f;
                b = 0.784f * 0.75f;

            }
        }

        // adapted from https://hst.sh/egaqereboy.cs by putan
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            short tileFrameX = tile.TileFrameX;
            short tileFrameY = tile.TileFrameY;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            Main.instance.TilesRenderer.GetTileDrawData(
                i,
                j,
                tile,
                tile.TileType,
                ref tileFrameX,
                ref tileFrameY,
                out int tileWidth,
                out int tileHeight,
                out int tileTop,
                out int halfBrickHeight,
                out int addFrX,
                out int addFrY,
                out SpriteEffects tileSpriteEffect,
                out Texture2D _,
                out Rectangle _,
                out Color _
                );

            var texture2D = ModContent.Request<Texture2D>(Texture + "_Glow").Value;
            float drawX = i * 16 - (int)Main.screenPosition.X - (tileWidth - 16f) / 2f;
            int drawY = j * 16 - (int)Main.screenPosition.Y;
            Vector2 drawPos = new Vector2(drawX, drawY + tileTop + halfBrickHeight) + zero;

            if (!TileDrawing.IsVisible(tile))
            {
                return;
            }
            if (tile.Slope == 0 && !tile.IsHalfBlock)
            {
                spriteBatch.Draw(
                texture2D,
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + zero,
                new Rectangle(tileFrameX, tileFrameY, 16, 16),
                Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
            else if (tile.IsHalfBlock)
            {
                spriteBatch.Draw(
                    texture2D,
                    new Vector2(drawX, drawY + 10) + zero,
                    new Rectangle(tileFrameX + addFrX, tileFrameY + addFrY + 10, tileWidth, 6),
                    Color.White * 0.25f, 0f, Vector2.Zero, 1f, tileSpriteEffect, 0f);
            }
            else
            {
                byte b = (byte)tile.Slope;
                for (int k = 0; k < 8; k++)
                {
                    int k2 = k << 1;
                    Rectangle frame = new Rectangle(tileFrameX + addFrX, tileFrameY + addFrY + k * 2, k2, 2);
                    int xOff = 0;
                    switch (b)
                    {
                        case 2:
                            frame.X = 16 - k2;
                            xOff = 16 - k2;
                            break;
                        case 3:
                            frame.Width = 16 - k2;
                            break;
                        case 4:
                            frame.Width = 14 - k2;
                            frame.X = k2 + 2;
                            xOff = k2 + 2;
                            break;
                    }

                    spriteBatch.Draw(
                        texture2D,
                        new Vector2(drawX + xOff, drawY + k * 2) + zero,
                        frame,
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, tileSpriteEffect, 0f);
                }
            }
        }

        // referenced AstralGrass from Calamity here
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            Tile up = Main.tile[i, j - 1];
            if (WorldGen.genRand.NextBool(35) && !WorldGen.SolidTile(i, j - 1) && WorldGen.TileEmpty(i, j - 1) && !(up.LiquidAmount > 0) && WorldGen.SolidTile(i, j))
            {
                up.TileType = (ushort)ModContent.TileType<BounshroomGrass>();
                up.HasTile = true;
                up.TileFrameY = 0;

                up.TileFrameX = (short)(WorldGen.genRand.Next(4) * 20);
                WorldGen.SquareTileFrame(i, j - 1, true);

                if (Main.dedServ)
                {
                    NetMessage.SendTileSquare(-1, i, j - 1, 3, TileChangeType.None);
                }
            }
        }
        public override bool SwitchTiles(int i, int j, Entity entity, Vector2 position, int width, int height, Vector2 oldPosition, int objType)
        {
            if (entity is Projectile _)
                return false;
            if (BigBounshroomTile.GetCD(entity) > 0)
                return false;
            Tile tile = Main.tile[i, j];
            if (tile.IsActuated)
            {
                return false;
            }
            // i heart collision!!
            Vector2 tilePos = Vector2.Zero;
            Vector2 tileCentre = tilePos + new Vector2(8, 8);
            tilePos.X = i * 16;
            tilePos.Y = j * 16;
            int rectHeight = 16;
            int rectWidth = 16;

            if (tile.BlockType == BlockType.HalfBlock)
            {
                tilePos.Y += 8f;
                rectHeight = 8;
            }

            var tileCoordinates = new Rectangle((int)tilePos.X, (int)tilePos.Y, rectWidth, rectHeight);
            var oldPlayerHitbox = new Rectangle((int)oldPosition.X, (int)oldPosition.Y, width, height);
            var playerHitbox = new Rectangle((int)position.X, (int)position.Y, width, height);
            var nextHitbox = new Rectangle((int)(position.X + entity.velocity.X), (int)(position.Y + entity.velocity.Y), width, height);
            if (!tileCoordinates.Intersects(playerHitbox) && tileCoordinates.Intersects(nextHitbox))
            {
                bool side = oldPlayerHitbox.Right < tileCoordinates.Left || oldPlayerHitbox.Left > tileCoordinates.Right;
                bool top = oldPlayerHitbox.Bottom < tileCoordinates.Top || oldPlayerHitbox.Top > tileCoordinates.Bottom;
                float mult = 0.8f;
                if (entity is NPC npc)
                    mult *= npc.knockBackResist;
                if (mult <= 0)
                    return false;
                if (side && !top)
                {
                    if (tile.Slope != SlopeType.Solid)
                    {
                        Vector4 PLEASE = Collision.SlopeCollision(oldPosition, entity.velocity, width, height);
                        entity.velocity *= new Vector2(-mult,0).RotateTowards(PLEASE.Z, 1f);
                    }
                    else
                        entity.velocity.X *= -mult;
                    if (Math.Abs(entity.velocity.X) < 3)
                        entity.velocity.X *= 0;
                    SoundEngine.PlaySound(SoundID.Item56, entity.position);
                    BigBounshroomTile.SetCD(entity, 20);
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

                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        if (entity is NPC npc2)
                            npc2.netUpdate = true;
                        NetMessage.SendData(MessageID.PlayerControls, number: entity.whoAmI);
                    }
                    return true;
                }
                if (top && !side)
                {
                    if (entity is Player player)
                    {
                        if (oldPlayerHitbox.Bottom < tileCoordinates.Top && player.controlJump) // above 
                        {
                            if (player.controlJump)
                                mult = 1.2f;
                            player.RefreshExtraJumps();
                        }
                    }
                    if (tile.Slope != SlopeType.Solid)
                    {
                        Vector4 PLEASE = Collision.SlopeCollision(oldPosition, entity.velocity, width, height);
                        entity.velocity *= new Vector2(0, -mult).RotateTowards(PLEASE.W, 1f);
                    }
                    else
                        entity.velocity.Y *= -mult;
                    if (Math.Abs(entity.velocity.Y) < 3)
                        entity.velocity.Y *= 0;
                    SoundEngine.PlaySound(SoundID.Item56, entity.position);
                    BigBounshroomTile.SetCD(entity, 10);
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
                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        if (entity is NPC npc2)
                            npc2.netUpdate = true;
                        NetMessage.SendData(MessageID.PlayerControls, number: entity.whoAmI);
                    }
                    return true;
                }
            }
            return false;
        }

        float InverseLerp(float a, float b, float t)
        {
            return MathHelper.Clamp((t - a) / (b - a),0,1);
        }
    }
}
