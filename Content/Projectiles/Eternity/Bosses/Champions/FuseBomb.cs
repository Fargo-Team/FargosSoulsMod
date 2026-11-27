using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.Champions.Earth;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Champions
{
    public class FuseBomb : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetDefaults()
        {
            Projectile.width = 300;
            Projectile.height = 300;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.extraUpdates = 1;

            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (NPC.golemBoss != -1 && Main.npc[NPC.golemBoss].active && Main.npc[NPC.golemBoss].type == NPCID.Golem) //during golem fight
            {
                target.AddBuff(BuffID.OnFire, 600);
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 600);

                if (Framing.GetTileSafely(Main.npc[NPC.golemBoss].Center).WallType != WallID.LihzahrdBrickUnsafe) //outside temple
                    target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 120);
            }

            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<EarthChampion>()))
            {
                target.AddBuff(BuffID.OnFire, 300);
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 300);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_OgreGroundPound, Projectile.Center);


            Projectile.position.X = Projectile.position.X + Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y + Projectile.height / 2f;
            Projectile.position.X = Projectile.position.X - Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y - Projectile.height / 2f;

            int max = 4;
            for (int i = 0; i < max; i++)
            {
                float rot = i * MathHelper.Pi / max;
                SparkParticleEmitter.SpawnSpark(new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = rot.ToRotationVector2() * 0.01f,
                    DrawColor = Color.OrangeRed,
                    Scale = new(3f),
                    Lifetime = 30
                });
            }

            new AlphaBloomParticle(Projectile.Center, Vector2.Zero, Color.Yellow, Vector2.One * 15f, Vector2.Zero, 30).Spawn();

            for (int i = 0; i < 120; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare, Scale: 2f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2CircularEdge(18, 18) * Main.rand.NextFloat(0.6f, 1f);
                d.customData = 0;
            }
        }
    }
}