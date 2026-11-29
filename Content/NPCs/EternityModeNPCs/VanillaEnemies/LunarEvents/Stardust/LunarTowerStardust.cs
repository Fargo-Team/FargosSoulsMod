using FargowiltasSouls.Content.BossBars;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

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
