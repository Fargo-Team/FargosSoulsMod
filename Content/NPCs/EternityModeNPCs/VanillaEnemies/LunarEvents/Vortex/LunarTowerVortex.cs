using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
    public class LunarTowerVortex : LunarTowers
    {
        public override NPCMatcher CreateMatcher() =>
            new NPCMatcher().MatchType(NPCID.LunarTowerVortex);
        public override int ShieldStrength { get => NPC.ShieldStrengthTowerVortex; set => NPC.ShieldStrengthTowerVortex = value; }
        public override int MaxShieldStrength => LunarTowerHealthbars.VortexPillarHealth;
    }
}
