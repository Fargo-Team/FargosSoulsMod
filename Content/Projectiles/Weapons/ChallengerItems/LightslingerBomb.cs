using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{

    public class LightslingerBomb : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Lifelight", "PixieNuke");
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public int frameX;
        public override void AI()
        {
            Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            Projectile.rotation = frameX == 0 ? Projectile.velocity.ToRotation() : 0;
            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 18; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireworkFountain_Pink);
                    d.velocity = Projectile.velocity * Main.rand.NextFloat(0.1f, 0.2f);
                }
                Projectile.ai[0] = 1;
            }

            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                Projectile.position -= Projectile.velocity * interpolant;
                if (frameX != 2)
                {
                    frameX = 2;
                    Projectile.frame = 0;
                }

                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = Main.projFrames[Type] - 1;
                }

                Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.1f);
            }
            else
            {
                if (Projectile.timeLeft < 40)
                    frameX = 1;
                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = 0;
                }
            }

        }

        public override bool? CanDamage() => Projectile.numHits == 0 ? base.CanDamage() : false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity *= 0.6f;
            if (Projectile.timeLeft > 20)
                Projectile.timeLeft = 20;
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.LifelightRuneSound, Projectile.Center);

            Projectile.Resize(200, 200);
            Projectile.ResetLocalNPCHitImmunity();
            Projectile.numHits = 0;

            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();

            for (int j = 0; j < 32; j++)
            {
                Vector2 offset = Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                Particle p = new SmallSparkle(Projectile.Center + offset, Main.rand.NextVector2Circular(0.2f, 0.2f), Color.DeepPink, Main.rand.NextFloat(0.8f, 1.2f), Main.rand.Next(20, 80));
                p.Spawn();
            }

            for (int j = 1; j <= 3; j++)
            {
                int amount = 16;
                int rotationDirection = Main.rand.NextBool() ? -1 : 1;
                for (int i = 0; i < amount; i++)
                {
                    double rad = Math.PI / (amount / 2) * i;
                    Vector2 vector = 4 * j * Vector2.UnitX.RotatedBy(rad);

                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vector, ModContent.ProjectileType<LightslingerShot>(), Projectile.damage / 4, Projectile.knockBack / 3, Projectile.owner, 1, rotationDirection);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center;
            Rectangle rect = new(96 * frameX, 98 * Projectile.frame, 96, 98);
            Vector2 origin = rect.Size() / 2f;
            Main.NewText(Projectile.direction);
            SpriteEffects effects = Projectile.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
            if (frameX != 0)
                effects = SpriteEffects.None;

            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                pos += Main.rand.NextVector2Circular(10, 10) * interpolant;
            }
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Color.White, Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}
