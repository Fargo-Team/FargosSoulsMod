using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Nebula
{
    public class LunarTowerNebula : LunarTowers
    {
        public override NPCMatcher CreateMatcher() =>
            new NPCMatcher().MatchType(NPCID.LunarTowerNebula);
        public override int ShieldStrength { get => NPC.ShieldStrengthTowerNebula; set => NPC.ShieldStrengthTowerNebula = value; }
        public override int MaxShieldStrength => LunarTowerHealthbars.NebulaPillarHealth;
    }
}
