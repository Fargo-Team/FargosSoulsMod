using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class DungeonSlime : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.DungeonSlime);
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            //npc.knockBackResist = 0f;

            //if (!npc.IsABestiaryIconDummy)
                //npc.scale *= 2;
        }

        public NPC SpikeBall;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                int spikeBall = NPC.NewNPC(npc.GetSource_FromAI(), (int)(npc.position.X + npc.width / 2), (int)(npc.position.Y + npc.height), NPCID.SpikeBall);
                if (spikeBall != Main.maxNPCs)
                {
                    Main.npc[spikeBall].scale = 1;
                    Main.npc[spikeBall].width = Main.npc[spikeBall].height = 22;
                    Main.npc[spikeBall].direction = npc.direction;
                    Main.npc[spikeBall].GetGlobalNPC<SpikeBall>().DungeonSlime = npc;
                    Main.npc[spikeBall].GetGlobalNPC<SpikeBall>().SpawnedByDungeonSlime = true;
                    SpikeBall = Main.npc[spikeBall];
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, spikeBall);
                }
            }
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            //target.AddBuff(BuffID.Blackout, 300);
        }

        public override void OnKill(NPC npc)
        {
            /*if (npc.HasValidTarget && Main.player[npc.target].ZoneDungeon && NPC.downedPlantBoss && FargoSoulsUtil.HostCheck)
            {
                int n = FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, NPCID.Paladin, velocity: new Vector2(Main.rand.NextFloat(-10, 10), Main.rand.NextFloat(-10, 0)));
                if (n != Main.maxNPCs)
                {
                    Main.npc[n].GetGlobalNPC<Paladin>().IsSmallPaladin = true;
                }
            }*/
        }
    }
}
