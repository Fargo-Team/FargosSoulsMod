using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class DragonFireball : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_711";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 180;
            Projectile.alpha = 60;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
        }

        Vector2 initialvel;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;
            Projectile.ai[1]++;
            if (initialvel.Length() < 36)
                initialvel *= 1.03f;

            if (Projectile.velocity == Vector2.Zero)
                Projectile.active = false;

            const int interval = 15;
            if (Projectile.ai[0] == 0)
            {
                initialvel = Projectile.velocity;
                Projectile.ai[0]++;
                Projectile.ai[1] = Main.rand.Next(interval);
                Projectile.localAI[1] = Main.rand.NextBool() ? 1 : -1;
                Projectile.netUpdate = true;
            }
            else
            {
                Projectile.velocity = initialvel.RotatedBy(Projectile.localAI[1] * Math.PI / 8 * Math.Sin(2f * MathHelper.Pi * Projectile.ai[1] / interval));
            }

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 180, false);
            target.AddBuff(BuffID.Oiled, 180, false);
            target.AddBuff(BuffID.BetsysCurse, 180, false);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileID.SolarWhipSwordExplosion, 0, 0, Main.myPlayer, 1, 1.5f);
            SoundEngine.PlaySound(SoundID.DD2_BetsysWrathImpact, Projectile.Center);

            for (int i = 0; i < 20; i++)
            {
                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2;
                Dust d = Dust.NewDustPerfect(pos, DustID.SolarFlare, Scale: Projectile.scale * 1.5f);
                d.velocity = Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 4;
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int num156 = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, t.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Color.Lerp(Color.DarkRed, Color.White, 0.6f);
            color26 = Projectile.GetAlpha(color26);
            color26.A = (byte)Projectile.alpha;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                float lerpamount = 0;
                if (i > 3 && i < 5)
                    lerpamount = 0.6f;
                if (i >= 5)
                    lerpamount = 0.8f;

                Color color27 = Color.Lerp(Color.Lerp(Color.DarkRed, Color.White, 0.6f), Color.Red, lerpamount) * 0.75f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, Projectile.rotation, origin2, Projectile.scale, effects, 0);

            return false;
        }
    }
}