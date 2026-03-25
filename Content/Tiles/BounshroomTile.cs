using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles
{
    public class BounshroomTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.GemsparkFramingTypes[Type] = Type;
            Main.tileBlockLight[Type] = true;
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
            num = fail ? 1 : 3;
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

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Tile[Type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Tile[Type].Value.Height / 42; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Main.tileFrame[Type]; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(tile.TileFrameX, tile.TileFrameY + y3, 16, 16);
            Vector2 origin2 = rectangle.Size() / 2f;
            Vector2 zero = new Vector2(Main.offScreenRange, Main.offScreenRange);
            //Rectangle frame = new(tile.TileFrameX, tile.TileFrameY + Main.tileFrame[Type], texture2D13.Width, texture2D13.Height);
            if (Main.drawToScreen)
            {
                zero = Vector2.Zero;
            }
            if (!TileDrawing.IsVisible(tile))
            {
                return;
            }
            Main.spriteBatch.Draw(
                ModContent.Request<Texture2D>(Texture + "_Glow").Value, 
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + zero, 
                new Rectangle?(rectangle), 
                Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }

        //wow thanks calamity mod (i dont know how to code)
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            Tile up = Main.tile[i, j - 1];
            Tile up2 = Main.tile[i, j - 2];
            if (WorldGen.genRand.NextBool(10) && !up.HasTile && !up2.HasTile && !(up.LiquidAmount > 0 && up2.LiquidAmount > 0) && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                up.TileType = (ushort)ModContent.TileType<BounshroomGrass>();
                up.HasTile = true;
                up.TileFrameY = 0;

                up.TileFrameX = (short)(WorldGen.genRand.Next(4) * 18);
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

            var tileCoordinates = new Rectangle(i * 16, j * 16, 16, 16);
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
                    entity.velocity.X *= -mult;
                    if (Math.Abs(entity.velocity.X) < 3)
                        entity.velocity.X *= 0;
                    SoundEngine.PlaySound(SoundID.Item56, entity.position);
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
                    return true;
                }
            }
            return false;
        }
    }
}
