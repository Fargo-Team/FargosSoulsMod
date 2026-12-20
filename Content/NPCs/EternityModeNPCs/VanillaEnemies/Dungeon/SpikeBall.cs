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
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class SpikeBall : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SpikeBall);

        public bool SpawnedByDungeonSlime;
        public int DungeonSlime;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(SpawnedByDungeonSlime);
            binaryWriter.Write(DungeonSlime);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            SpawnedByDungeonSlime = binaryReader.ReadBoolean();
            DungeonSlime = binaryReader.ReadInt32();
        }

        public override void AI(NPC npc)
        {
            if (npc.ai[3] != 1) npc.ai[3] = 1;
            NPC dslime = Main.npc[DungeonSlime];
            if (dslime != null && dslime.Alive())
            {
                npc.ai[1] = dslime.Center.X;
                npc.ai[2] = dslime.Center.Y;
                npc.position += dslime.velocity;

                if (dslime.type != NPCID.DungeonSlime)
                    Kill(npc);
            }
            else Kill(npc);
        }

        public void Kill(NPC npc)
        {
            npc.active = false;
            if (SpawnedByDungeonSlime)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.LeashBreak, npc.Center);
                Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.velocity, ModContent.ProjectileType<LooseSpikeBall>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1);
            }
        }

        public override bool CheckDead(NPC npc)
        {
            NPC dslime = Main.npc[DungeonSlime];
            if (dslime == null || !dslime.Alive())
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
