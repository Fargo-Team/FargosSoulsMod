using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class BlazingWheel : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BlazingWheel);

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.scale *= 1.5f;

            npc.dontTakeDamage = false;
            npc.lifeMax = 75;
            npc.defense = 25;

            npc.value = 450;
            npc.HitSound = SoundID.LiquidsWaterLava;
            npc.DeathSound = SoundID.NPCDeath55;
            npc.lavaImmune = true;
        }

        private int directionCounter = 600;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(directionCounter);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            directionCounter = binaryReader.ReadInt32();
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);
            if (--directionCounter <= 0)
            {
                npc.direction = -npc.direction;
                directionCounter = Main.rand.Next(300, 900);
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }

        public override void OnKill(NPC npc)
        {
            for (int i = 0; i < 40; i++)
            {
                int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.InfernoFork, Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1));
                Main.dust[d].noGravity = true;
            }
        }
    }
}
