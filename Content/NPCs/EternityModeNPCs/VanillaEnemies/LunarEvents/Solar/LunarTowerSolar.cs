using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
    public class LunarTowerSolar : LunarTowers
    {
        public override NPCMatcher CreateMatcher() =>
            new NPCMatcher().MatchType(NPCID.LunarTowerSolar);
        public override int ShieldStrength { get => NPC.ShieldStrengthTowerSolar; set => NPC.ShieldStrengthTowerSolar = value; }
        public override int MaxShieldStrength => LunarTowerHealthbars.SolarFlarePillarHealth;
    }
}
