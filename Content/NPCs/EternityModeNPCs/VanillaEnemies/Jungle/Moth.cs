using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Jungle;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle
{
    public class Moth : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Moth);

        public int Counter;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
        }

        public override void AI(NPC npc)
        {
            if (!Collision.SolidCollision(npc.position + npc.velocity, npc.width, npc.height))
                npc.position += npc.velocity;

            Lighting.AddLight(npc.Center, TorchID.Purple); //this is mostly for the blackout debuff

            if (npc.life < npc.lifeMax)
            {
                if (Counter >= 0)
                {
                    npc.velocity *= 0.94f;
                    SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(npc.Hitbox), npc.velocity, Color.Purple, 40, 0.5f, 1f);
                }
                if (Counter++ >= 60)
                {
                    SoundEngine.PlaySound(SoundID.Zombie125 with { Pitch = 0.4f }, npc.Center);
                    Counter = -330;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int debuff = Main.rand.Next(9);
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<MothWave>(), 0, 0f, Main.myPlayer, ai1: debuff);
                    }
                }
            }
        }
    }
}
