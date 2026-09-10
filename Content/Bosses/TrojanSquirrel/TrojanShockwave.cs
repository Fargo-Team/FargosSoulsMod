using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Escarghost
{
    public class TrojanShockwave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 64;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 45; i++)
            {
                Vector2 pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                new SmokeCloudParticle(pos, vel, Main.rand.NextBool(3) ? Color.PaleGoldenrod : Color.OrangeRed, 60, 0.3f, 1f).Spawn();

                
            }
            for (int i = 0; i < 22; i++)
            {
                Vector2 pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                new SmokeParticle(pos, vel, Color.Black, 40, 0.8f, 0.02f, Main.rand.NextFloat(MathHelper.TwoPi), true).Spawn();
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
