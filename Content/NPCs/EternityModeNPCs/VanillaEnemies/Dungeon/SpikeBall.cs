using System.IO;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class SpikeBall : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SpikeBall);

        public bool SpawnedByDungeonSlime;
        public NPC DungeonSlime;
        public override bool SafePreAI(NPC npc)
        {
            return base.SafePreAI(npc);
        }

        public override void AI(NPC npc)
        {
            if (npc.ai[3] != 1) npc.ai[3] = 1;
            if (DungeonSlime != null && DungeonSlime.Alive())
            {
                npc.ai[1] = DungeonSlime.Center.X;
                npc.ai[2] = DungeonSlime.Center.Y;
                npc.position += DungeonSlime.velocity;

                if (DungeonSlime.type != NPCID.DungeonSlime)
                    Kill(npc);
            }
            else Kill(npc);
        }

        public void Kill(NPC npc)
        {
            npc.active = false;
            SoundEngine.PlaySound(FargosSoundRegistry.LeashBreak, npc.Center);
            if (SpawnedByDungeonSlime)
                Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.velocity, ModContent.ProjectileType<LooseSpikeBall>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1);
        }

        public override bool CheckDead(NPC npc)
        {
            if (DungeonSlime == null || !DungeonSlime.Alive())
            {
                npc.life = 0;
                npc.dontTakeDamage = false;
                npc.HitEffect();
                return true;
            }
            return base.CheckDead(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
        }
    }
}
