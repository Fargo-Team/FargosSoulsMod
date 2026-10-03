 
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Lifelight
{

    public class PixieBombExplosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Lifelight.PixieBombExplosion.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 3600;
            if (Main.getGoodWorld)
                Projectile.timeLeft *= 10;
        }

        public override bool? CanDamage() => Projectile.alpha < 100;

        public static int MaxTime => Main.getGoodWorld ? 2400 * 10 : 2400;

        public override void AI()
        {

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            if (Main.rand.NextBool(6))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemTopaz);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 0.5f;
            }

            // obliterate big pixies caught in the deathray's sweep
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.Alive() && p.type == ModContent.ProjectileType<LifelightDeathray>())
                {
                    float zero = 0;
                    if (Collision.CheckAABBvLineCollision(Projectile.Hitbox.TopLeft(), Projectile.Hitbox.Size(), p.Center,
                        p.Center + p.velocity * p.localAI[1], 22f * p.scale + Projectile.height, ref zero))
                    {
                        for (int greeble = 0; greeble < 24; greeble++)
                        {
                            int d2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemTopaz);
                            Main.dust[d2].noGravity = true;
                            Main.dust[d2].velocity *= 0.8f;
                        }
                        SoundEngine.PlaySound(SoundID.NPCDeath7 with { Volume = 0.12f }, Projectile.Center);
                        Projectile.Kill();
                    }
                }
            }

            if (Projectile.ai[0] > MaxTime - 30)
            {
                Projectile.alpha += 8;
                if (Projectile.alpha > 255)
                    Projectile.alpha = 255;
            }

            if (Projectile.ai[0] > MaxTime || NPC.CountNPCS(ModContent.NPCType<Lifelight>()) < 1)
            {
                for (int i = 0; i < 20; i++)
                {
                    int d2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemTopaz);
                    Main.dust[d2].noGravity = true;
                    Main.dust[d2].velocity *= 0.5f;
                }
                Projectile.Kill();
            }
            Projectile.ai[0] += 1f;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 4);
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity * 0.9f;

        public override bool PreDraw(ref Color lightColor)
        {

            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture.Width, num156);
            Vector2 origin = rectangle.Size() / 2f;

            Main.EntitySpriteDraw(texture, drawPos, rectangle, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
