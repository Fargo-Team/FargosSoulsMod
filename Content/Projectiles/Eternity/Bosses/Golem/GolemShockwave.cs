using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Escarghost
{
    public class GolemShockwave : ModProjectile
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
                Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 4);
                bool recolor = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
                Color c = recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed;
                new SmokeCloudParticle(pos, vel, Main.rand.NextBool(5) ? c : Color.WhiteSmoke, 80, 0.3f, 1f).Spawn();
            }

            if (Projectile.ai[0] == 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    int dif = Projectile.width;
                    var pos2 = FargoSoulsUtil.FindGround(Projectile.Center + Vector2.UnitX * i * dif, true);
                    pos2.Y -= 16;
                    Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos2, Vector2.Zero, ModContent.ProjectileType<GolemShockwave>(), Projectile.damage, 3f, Main.myPlayer, ai0: i);
                }
                
            }
            else if (Math.Abs(Projectile.ai[0]) < (WorldSavingSystem.MasochistModeReal ? 16 : 2))
            {
                int i = Math.Sign(Projectile.ai[0]) + (int)Projectile.ai[0];
                int dif = Projectile.width;
                var pos2 = FargoSoulsUtil.FindGround(Projectile.Center + Vector2.UnitX * Math.Sign(Projectile.ai[0]) * dif, true);
                pos2.Y -= 16;
                if (!Collision.CanHitLine(Projectile.Center, 1, 1, pos2, 1, 1))
                    return;
                Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos2, Vector2.Zero, ModContent.ProjectileType<GolemShockwave>(), Projectile.damage, 3f, Main.myPlayer, ai0: i);
            }
            return;
        }
    }
}
