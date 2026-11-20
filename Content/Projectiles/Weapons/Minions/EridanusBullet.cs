using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class EridanusBullet : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.BlackBolt);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 24;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.scale = 1.5f;
            Projectile.extraUpdates = 2;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);

            int ai0 = (int)Projectile.ai[0];
            if (ai0 > -1 && ai0 < Main.maxNPCs && Main.npc[ai0].active && Main.npc[ai0].CanBeChasedBy())
            {
                float desiredFlySpeedInPixelsPerFrame = 13;
                float amountOfFramesToLerpBy = 8; // minimum of 1, please keep in full numbers even though it's a float!
                Vector2 desiredVelocity = Projectile.SafeDirectionTo(Main.npc[ai0].Center) * desiredFlySpeedInPixelsPerFrame;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
            }
            else Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 600, prioritizeBoss: true);

            if (Projectile.alpha <= 0)
            {
                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Wraith, Scale: 2f);
                    d.noGravity = true;
                    d.velocity *= 0.3f;
                    d.velocity -= Projectile.velocity * 0.25f;
                    d.noLight = true;
                }
                if (Main.rand.NextBool(5))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, Scale: 0.8f);
                    d.velocity = -Projectile.velocity.RotatedByRandom(MathHelper.PiOver4) / 2f * Main.rand.NextFloat();
                    d.velocity.Y -= 1;
                    d.noLight = true;
                }
            }
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 55;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }

            /*float opacity = MathHelper.Lerp(0.25f, 0.5f, Math.Min(Projectile.velocity.Length(), 25f) / 25f);
            Vector2 scale = new(Projectile.width / 50f, Projectile.velocity.Length() / Projectile.width);
            float rot = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, DrawColor = Color.Cyan * opacity, Lifetime = 8, Scale = scale, Rotation = rot };
            BloomParticleEmitter.SpawnFadingBloom(p, pixelated: true, fadeInRatio: 0.01f, fadeOutRatio: 0.1f);*/
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity, Vector2.Zero, ModContent.ProjectileType<EridanusExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            SoundEngine.PlaySound(SoundID.Item94, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, Scale: 0.8f);
                d.velocity = Projectile.velocity.RotatedByRandom(MathHelper.PiOver4) * 0.7f * Main.rand.NextFloat(0.4f, 1.5f);
                d.velocity.Y -= 1;
                d.noLight = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(Color.Black, Color.White, 0.3f) * Projectile.Opacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Vector2 origin = t.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 3)
            {
                Color oldColor = Projectile.GetAlpha(lightColor);
                oldColor = (Color)(oldColor * ((float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]));
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                float oldRot = Projectile.oldRot[i];
                float scale = MathHelper.Lerp(1f, Projectile.scale, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]);
                Main.EntitySpriteDraw(t, oldPos, null, oldColor * Projectile.Opacity, oldRot, origin, scale, spriteEffects, 0);
            }
            Color outline = new(0, 150, 180, 120);
            for (int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(TextureAssets.Extra[ExtrasID.BlackBolt].Value, Projectile.GetDrawPosition() + Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * i) * 4f, null, outline * Projectile.Opacity, Projectile.rotation, t.Size() / 2, Projectile.scale, spriteEffects);
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);

            return false;
        }
    }

    public class EridanusExplosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.EridanusBullet.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 120;
            Projectile.height = 120;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.alpha = 0;
            Projectile.timeLeft = 600;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 0;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= 7) //earlier than the actual frame count bc i dont like the last frame
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }
}