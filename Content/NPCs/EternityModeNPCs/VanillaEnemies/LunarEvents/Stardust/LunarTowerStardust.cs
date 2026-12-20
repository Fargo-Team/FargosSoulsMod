using FargowiltasSouls.Core.NPCMatching;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
    public class LunarTowerStardust : LunarTowers
    {
        public override NPCMatcher CreateMatcher() =>
            new NPCMatcher().MatchType(NPCID.LunarTowerStardust);
        public override int ShieldStrength { get => NPC.ShieldStrengthTowerStardust; set => NPC.ShieldStrengthTowerStardust = value; }
        public override int MaxShieldStrength => LunarTowerHealthbars.StardustPillarHealth;
    }
}
