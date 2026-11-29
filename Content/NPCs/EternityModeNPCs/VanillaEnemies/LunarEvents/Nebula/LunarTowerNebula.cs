using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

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
