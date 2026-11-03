using System;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanShockwave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;
        }

        public override void OnKill(int timeLeft)
        {
            Rectangle area = Projectile.Hitbox;
            area.Inflate(0, -32);
            for (int i = 0; i < 45; i++)
            {
                Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(area), vel, Main.rand.NextBool(3) ? Color.PaleGoldenrod : Color.OrangeRed, 60, 0.3f, 1f).Spawn();
            }
            for (int i = 0; i < 22; i++)
            {
                Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                ParticleSpawnSettings p = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(area), Velocity = vel, DrawColor = Color.Black, Lifetime = 40, Scale = new(1.6f) };
                SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.04f, rotationOffset: Main.rand.NextFloat(MathHelper.TwoPi), fadeToGray: true, drawLayer: Common.Graphics.Layering.DrawLayer.AfterNPCs);
            }

            if (Projectile.ai[0] == 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    int dif = Projectile.width;
                    var pos2 = FargoSoulsUtil.FindGround(Projectile.Center + Vector2.UnitX * i * dif, true);
                    pos2.Y -= 16;
                    Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos2, Vector2.Zero, ModContent.ProjectileType<TrojanShockwave>(), Projectile.damage, 3f, Main.myPlayer, ai0: i);
                }
                
            }
            else if (Math.Abs(Projectile.ai[0]) < (WorldSavingSystem.MasochistModeReal ? 8 : 5))
            {
                int i = Math.Sign(Projectile.ai[0]) + (int)Projectile.ai[0];
                int dif = Projectile.width;
                var pos2 = FargoSoulsUtil.FindGround(Projectile.Center + Vector2.UnitX * Math.Sign(Projectile.ai[0]) * dif, true);
                pos2.Y -= 16;
                Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos2, Vector2.Zero, ModContent.ProjectileType<TrojanShockwave>(), Projectile.damage, 3f, Main.myPlayer, ai0: i);
            }
            return;
        }
    }
}
