using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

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
