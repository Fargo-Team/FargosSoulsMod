using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee
{
    public class BeeField : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = 140;
            Projectile.height = 140;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60 * 60;
        }
        public ref float Duration => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public override bool? CanDamage() => false;
        public override void AI()
        {

            BeeZone(Projectile.Center, Projectile.width / 2, (int)Timer, Projectile.InheritSource(Projectile));

            if (++Timer > Duration)
            {
                Projectile.Kill();
            }
        }

        public static void BeeZone(Vector2 pos, int range, int timer, IEntitySource source)
        {
            float freq = range / 180f;
            freq = Math.Min(freq, 1);
            if (Main.rand.NextBool(freq))
            {
                for (int i = 0; i < 2; i++)
                    new SmokeCloudParticle(pos + Main.rand.NextVector2Circular(range, range), Main.rand.NextVector2Circular(4, 4), Color.Goldenrod, 60, 0.5f, 1f).Spawn();

                if (timer % 1 == 0 && FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(source, pos + Main.rand.NextVector2Circular(range, range) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 40);
                }
            }
            

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && !player.dead && player.Distance(pos) < range)
                {
                    int buffIndex = player.FindBuffIndex(ModContent.BuffType<BeeDamageBuff>());

                    int minTime = 1;
                    int maxTime = 5;

                    if (buffIndex == -1)
                        player.AddBuff(ModContent.BuffType<BeeDamageBuff>(), (int)(minTime * 60));
                    else
                    {

                        player.buffTime[buffIndex] = Math.Min(player.buffTime[buffIndex] + 4, (int)(maxTime * 60));
                    }
                }
            }
        }
    }
}
