using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents
{
    public abstract class LunarTowers : PillarBehaviour
    {
        public abstract int ShieldStrength { get; set; }
        public abstract int MaxShieldStrength { get; }
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
        }
        public sealed override void AI(NPC npc)
        {
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && !Main.LocalPlayer.ghost)
            {
                if (npc.type == NPCID.LunarTowerSolar && Main.LocalPlayer.ZoneTowerSolar)
                    Main.LocalPlayer.AddBuff(ModContent.BuffType<SolarResonance>(), 2);
                else if (npc.type == NPCID.LunarTowerVortex && Main.LocalPlayer.ZoneTowerVortex)
                    Main.LocalPlayer.AddBuff(ModContent.BuffType<VortexResonance>(), 2);
                else if (npc.type == NPCID.LunarTowerNebula && Main.LocalPlayer.ZoneTowerNebula)
                    Main.LocalPlayer.AddBuff(ModContent.BuffType<NebulaResonance>(), 2);
                else if (npc.type == NPCID.LunarTowerStardust && Main.LocalPlayer.ZoneTowerStardust)
                    Main.LocalPlayer.AddBuff(ModContent.BuffType<StardustResonance>(), 2);
            }
            if (npc.dontTakeDamage && npc.life > npc.lifeMax / 2 && ShieldStrength > 0)
            {
                if (npc.type == NPCID.LunarTowerVortex)
                {
                    //npc.ai[1] = 300; // no little portal
                }
                if (ShieldStrength <= NPC.ShieldStrengthTowerMax - MaxShieldStrength)
                {
                    ShieldStrength = 0;
                    npc.netUpdate = true;
                    npc.dontTakeDamage = false;
                    NetSync(npc);
                }
                if (npc.life < npc.lifeMax)
                {
                    npc.life = npc.lifeMax;
                }
            }
        }
    }
    public class LunarTowerGlobalNPC : GlobalNPC
    {
        public override void Load()
        {
            On_NPC.DoDeathEvents += DoDeathEvents;
        }
        public static void DoDeathEvents(On_NPC.orig_DoDeathEvents orig, NPC self, Player closestPlayer)
        {
            if (ModeHandler.EternityMode) // prevent npcs from counting to pillar progress
            {
                if (self.type is NPCID.SolarDrakomireRider or NPCID.SolarSpearman)
                    return;
                if (self.type is NPCID.VortexHornet or NPCID.VortexLarva)
                    return;
            }
            orig(self, closestPlayer);
        }
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!ModeHandler.EternityMode)
                return;

            if (spawnInfo.Player.ZoneTowerSolar)
            {
                pool.Remove(0);
                if (!NPC.AnyNPCs(NPCID.SolarCrawltipedeHead))
                    pool[NPCID.SolarCrawltipedeHead] = 1f;
                pool[NPCID.SolarCorite] = 1f;
                if (!NPC.AnyNPCs(NPCID.SolarDrakomireRider))
                    pool[NPCID.SolarDrakomireRider] = 1f;
                pool[NPCID.SolarSolenian] = 1f;
                pool[NPCID.SolarSroller] = 1f;

            }

            if (spawnInfo.Player.ZoneTowerVortex)
            {
                pool.Remove(0);
                pool[NPCID.VortexRifleman] = 0.7f; // storm diver
                pool[NPCID.VortexSoldier] = 0.7f; // vortexian
                pool[NPCID.VortexHornetQueen] = 0.5f;
            }

            if (spawnInfo.Player.ZoneTowerNebula)
            {
                pool.Remove(0);
                if (NPC.CountNPCS(NPCID.NebulaHeadcrab) < 3)
                    pool[NPCID.NebulaHeadcrab] = 1f; // brain suckler
                if (NPC.CountNPCS(NPCID.NebulaBrain) < 2)
                    pool[NPCID.NebulaBrain] = 0.6f; // nebula floater
                if (!NPC.AnyNPCs(NPCID.NebulaBeast))
                    pool[NPCID.NebulaBeast] = 0.6f; // evolution beast
                if (NPC.CountNPCS(NPCID.NebulaSoldier) < 2)
                    pool[NPCID.NebulaSoldier] = 0.6f; // predictor
            }

            if (spawnInfo.Player.ZoneTowerStardust)
            {
                pool.Remove(0);
                if (NPC.CountNPCS(NPCID.StardustCellBig) < 3)
                    pool[NPCID.StardustCellBig] = 1f;
                if (NPC.CountNPCS(NPCID.StardustSoldier) < 2)
                    pool[NPCID.StardustSoldier] = 0.6f; // stargazer
                if (NPC.CountNPCS(NPCID.StardustJellyfishBig) < 2)
                    pool[NPCID.StardustJellyfishBig] = 0.6f; // flow invader
                if (NPC.CountNPCS(NPCID.StardustSpiderBig) < 1)
                    pool[NPCID.StardustSpiderBig] = 0.6f; // twinkle popper
                if (NPC.CountNPCS(NPCID.StardustWormHead) < 1)
                    pool[NPCID.StardustWormHead] = 0.6f; // milkyway weaver
            }
        }
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (!ModeHandler.EternityMode)
                return;
            if (player.ZoneTowerSolar)
            {
                spawnRate = (int)(spawnRate * 1.25f);
                maxSpawns = (int)(maxSpawns + 1) / 2;
            }
            if (player.ZoneTowerVortex)
            {
                spawnRate = (int)(spawnRate * 1.25f);
                maxSpawns = (int)(maxSpawns + 1) / 2;
                
            }
            if (player.ZoneTowerNebula)
            {
                spawnRate = (int)(spawnRate * 1.25f);
                maxSpawns = (int)(maxSpawns + 1) / 2;
            }

            if (player.ZoneTowerStardust)
            {
                spawnRate = (int)(spawnRate * 1.25f);
                maxSpawns = (int)(maxSpawns + 1) / 2;
            }
        }
    }
    public class LunarTowerHealthbars : ModSystem
    {
        public static int SolarFlarePillarHealth => 25;
        public static int VortexPillarHealth => 20;
        public static int NebulaPillarHealth => 35;
        public static int StardustPillarHealth => 35;
        public static bool Condition => ModeHandler.EternityMode;
        public override void Load()
        {
            On_SolarFlarePillarBigProgressBar.GetCurrentShieldValue += SolarFlare_GetCurrentShieldValue;
            On_SolarFlarePillarBigProgressBar.GetMaxShieldValue += SolarFlare_GetMaxShieldValue;

            On_VortexPillarBigProgressBar.GetCurrentShieldValue += Vortex_GetCurrentShieldValue;
            On_VortexPillarBigProgressBar.GetMaxShieldValue += Vortex_GetMaxShieldValue;

            On_NebulaPillarBigProgressBar.GetCurrentShieldValue += Nebula_GetCurrentShieldValue;
            On_NebulaPillarBigProgressBar.GetMaxShieldValue += Nebula_GetMaxShieldValue;

            On_StardustPillarBigProgressBar.GetCurrentShieldValue += Stardust_GetCurrentShieldValue;
            On_StardustPillarBigProgressBar.GetMaxShieldValue += Stardust_GetMaxShieldValue;
        }
        public static float SolarFlare_GetCurrentShieldValue(On_SolarFlarePillarBigProgressBar.orig_GetCurrentShieldValue orig, SolarFlarePillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret -= NPC.ShieldStrengthTowerMax - SolarFlarePillarHealth;
            }
            return ret;
        }
        public static float SolarFlare_GetMaxShieldValue(On_SolarFlarePillarBigProgressBar.orig_GetMaxShieldValue orig, SolarFlarePillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret = SolarFlarePillarHealth;
            }
            return ret;
        }

        public static float Vortex_GetCurrentShieldValue(On_VortexPillarBigProgressBar.orig_GetCurrentShieldValue orig, VortexPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret -= NPC.ShieldStrengthTowerMax - VortexPillarHealth;
            }
            return ret;
        }
        public static float Vortex_GetMaxShieldValue(On_VortexPillarBigProgressBar.orig_GetMaxShieldValue orig, VortexPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret = VortexPillarHealth;
            }
            return ret;
        }

        public static float Nebula_GetCurrentShieldValue(On_NebulaPillarBigProgressBar.orig_GetCurrentShieldValue orig, NebulaPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret -= NPC.ShieldStrengthTowerMax - NebulaPillarHealth;
            }
            return ret;
        }
        public static float Nebula_GetMaxShieldValue(On_NebulaPillarBigProgressBar.orig_GetMaxShieldValue orig, NebulaPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret = NebulaPillarHealth;
            }
            return ret;
        }

        public static float Stardust_GetCurrentShieldValue(On_StardustPillarBigProgressBar.orig_GetCurrentShieldValue orig, StardustPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret -= NPC.ShieldStrengthTowerMax - StardustPillarHealth;
            }
            return ret;
        }
        public static float Stardust_GetMaxShieldValue(On_StardustPillarBigProgressBar.orig_GetMaxShieldValue orig, StardustPillarBigProgressBar self)
        {
            var ret = orig(self);
            if (Condition)
            {
                ret = StardustPillarHealth;
            }
            return ret;
        }
    }
}
