using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class DungeonTeleporters : Teleporters
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.DarkCaster,
            NPCID.DiabolistRed,
            NPCID.DiabolistWhite,
            NPCID.Necromancer,
            NPCID.NecromancerArmored,
            NPCID.RaggedCaster,
            NPCID.RaggedCasterOpenCoat
        );

        public override void OnFirstTick(NPC npc)
        {
            DoTeleport = true;
            TeleportTimer = TeleportThreshold - 6;
        }

        public override void AI(NPC npc)
        {
            if (npc.HasValidTarget && !Main.player[npc.target].ZoneDungeon && !DoTeleport)
            {
                DoTeleport = true;
                TeleportTimer = TeleportThreshold - 420; //occasionally teleport outside dungeon
            }

            base.AI(npc);
        }
    }
}
