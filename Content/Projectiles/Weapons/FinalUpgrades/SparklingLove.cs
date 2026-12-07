using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class SparklingLove : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 150;
            Projectile.aiStyle = -1;
            Projectile.scale = 0;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Lighting.AddLight(Projectile.Center, Color.HotPink.ToVector3());
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
            }

            if (Projectile.ai[0] == 0)
            {
                if (Projectile.scale < 1f)
                    Projectile.scale += 0.1f;
                if (Projectile.Distance(player.Center) > 800)
                {
                    Projectile.ai[0] = 1;
                    Projectile.netUpdate = true;

                    if (Projectile.localAI[1] == 0)
                        Projectile.localAI[1] = 1;
                }
            }
            else
            {
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, player.Center + player.velocity, Projectile.velocity, 1f, 1f, true);

                if (Projectile.Distance(player.Center) <= Projectile.velocity.Length())
                    Projectile.Kill();

                if (Projectile.Distance(player.Center) <= Projectile.velocity.Length() * 6 && Projectile.scale > 0f)
                    Projectile.scale -= 0.1f;
            }

            if (Projectile.localAI[1] == 1)
            {
                Projectile.localAI[1] = 2;
                //HeartBurst(Projectile.Center);
            }

            Projectile.rotation -= Projectile.velocity.Length() * 0.015f;
            Projectile.Resize((int)(100 * Projectile.scale), (int)(100 * Projectile.scale));

            for (int i = 0; i < 1; i++)
            {
                ParticleSpawnSettings p = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = Main.rand.NextVector2Circular(2, 2), DrawColor = Color.Pink * 0.7f, Scale = new(Main.rand.NextFloat(0.3f, 0.7f)), Lifetime = Main.rand.Next(20, 41) };
                SparkleParticleEmitter.SpawnSmallSparkle(p);
                Particle p2 = new HeartParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(3, 3), Color.Red * 0.3f, 0.7f, 20, false).Spawn();
                p2.Rotation = Main.rand.NextFloat(-0.2f, 0.2f);
                p2.Spawn();
            }
        }

        private void HeartBurst(Vector2 spawnPos)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Pitch = 0.3f, Volume = 0.7f}, spawnPos);
            if (Projectile.owner != Main.myPlayer)
                return;

            for (int i = 0; i < 8; i++)
            {
                Vector2 vel = 12f * Vector2.Normalize(Projectile.velocity).RotatedBy(Math.PI / 4 * (i + 0.5));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<SparklingLoveHeart>(), (int)(Projectile.damage / 1.5f), Projectile.knockBack, Projectile.owner, -1, 45);
                FargoSoulsUtil.HeartDust(spawnPos, vel.ToRotation(), vel);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            //if (Projectile.localAI[1] == 0)
            {
                //Projectile.localAI[1] = 2;
                HeartBurst(target.Center);
            }

            target.AddBuff(BuffID.Lovestruck, 300);
            target.immune[Projectile.owner] = 6;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Projectile.GetAlpha(lightColor);
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            Texture2D texture2D14 = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove_glow.Asset.Value;
            Main.EntitySpriteDraw(texture2D14, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}