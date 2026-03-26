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
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles
{
    public class BigBounshroomTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileSolidTop[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.MushroomBiome[Type] = 1;
            
            DustType = ModContent.DustType<BounshroomDust>();

            AddMapEntry(new Color (102, 52, 209));

            //placement
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 18];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.StyleMultiplier = 1;
            TileObjectData.newTile.RandomStyleRange = 3;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
        }
        
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
  
                r = 0.467f * 0.75f;
                g = 0.255f * 0.75f;
                b = 0.784f * 0.75f;
        }

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            short tileFrameX = tile.TileFrameX;
            short tileFrameY = tile.TileFrameY;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
       
            if (!TileDrawing.IsVisible(tile))
            {
                return;
            }

            spriteBatch.Draw(
                ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + zero,
                new Rectangle(tileFrameX, tileFrameY, 16, 16),
                Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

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
                    Dust.NewDust(entity.position, tile.TileFrameX, entity.height, ModContent.DustType<BounshroomDust>());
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
                    Dust.NewDust(entity.position, entity.width, tile.TileFrameY, ModContent.DustType<BounshroomDust>());
                    return true;
                }
            }
            return false;
        }
    }
}
