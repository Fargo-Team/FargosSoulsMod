using System;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class SparklingLoveHeart : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern.FakeHeart.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.timeLeft = 300;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.ai[0] = -1;
            }

            if (Projectile.ai[0] >= 0 && Projectile.ai[0] < Main.maxNPCs)
            {
                int ai0 = (int)Projectile.ai[0];
                if (Main.npc[ai0].CanBeChasedBy() && Projectile.Distance(Main.npc[ai0].Center) > Math.Min(Main.npc[ai0].height, Main.npc[ai0].width) / 2)
                {
                    double num4 = (Main.npc[ai0].Center - Projectile.Center).ToRotation() - Projectile.velocity.ToRotation();
                    if (num4 > Math.PI)
                    {
                        num4 -= 2.0 * Math.PI;
                    }

                    if (num4 < -1.0 * Math.PI)
                    {
                        num4 += 2.0 * Math.PI;
                    }

                    Projectile.velocity = Projectile.velocity.RotatedBy(num4 * 0.3f);
                }
                else
                {
                    Projectile.ai[0] = -1f;
                    Projectile.ai[1] = 18f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                if (--Projectile.ai[1] < 0f)
                {
                    Projectile.ai[1] = 18f;
                    Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1700f);
                    Projectile.netUpdate = true;
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation() - (float)Math.PI / 2;
            if (Projectile.timeLeft < 10)
                Projectile.scale -= ContentSamples.ProjectilesByType[Type].scale * 0.1f;

            Color f = Color.Lerp(Color.Lerp(Color.Red, Color.DeepPink, Main.rand.NextFloat(0.1f, 0.9f)) * Projectile.Opacity * 0.75f, Color.Transparent, 0.25f);
            Particle p = new HeartParticle(Projectile.Center, Vector2.Zero, f * 0.5f, 1f * Projectile.scale, 20 / Projectile.MaxUpdates, false);
            p.Rotation = Projectile.rotation;
            p.Spawn();
        }

        public override void OnKill(int timeLeft)
        {

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Lovestruck, 300);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, lightColor.G, lightColor.B, lightColor.A);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}