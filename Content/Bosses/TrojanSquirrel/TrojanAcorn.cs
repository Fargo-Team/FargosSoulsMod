using System.Collections.Generic;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanAcorn : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanAcorn";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;
            Projectile.hide = true;
            CooldownSlot = ImmunityCooldownID.General;
        }

        public override void AI()
        {
            if (Projectile.ai[1] >= 1)
            {
                Projectile.velocity.X *= 0.1f;
                Projectile.velocity.Y *= 0.8f;
                Projectile.timeLeft = 2;
                if (Projectile.ai[1]++ >= 10)
                    Projectile.Opacity -= 0.1f;
                if (Projectile.Opacity <= 0f)
                    Projectile.Kill();
            }
            else
            {
                Projectile.velocity.Y += 0.2f;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 4;
            height /= 4;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            //IF YOU DRAW BEHIND TREES I WILL KILL MYSELF
            behindNPCsAndTiles.Add(index);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.X != Projectile.velocity.X || oldVelocity.Y < 0) //if hitting wall from side or bottom
                return base.OnTileCollide(oldVelocity);
            if (Projectile.ai[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                Projectile.ai[1] = 1;
            }
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] < 1)
            {
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                for (int i = 0; i < 4; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, Alpha: 50, Scale: Main.rand.NextFloat(0.75f, 1.25f));
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else d.scale *= 0.7f;
                }
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BrownMoss, Alpha: 50, Scale: Main.rand.NextFloat(0.9f, 1.1f));
                l.velocity = -Projectile.oldVelocity.RotatedByRandom(MathHelper.Pi / 20) / 5;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.FlipVertically : SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.White * Projectile.Opacity * 0.5f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}