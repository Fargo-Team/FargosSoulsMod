using Fargowiltas;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.Reflection;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class PirateSystem : ModSystem
    {
        public static int maxInvasionProgress = 120;
        public override void PreUpdateInvasions()
        {
            if (!ModeHandler.EternityMode)
            {
                return;
            }
            if (Main.invasionType == InvasionID.PirateInvasion)
            {
                //Main.invasionSize = 120;
                if (Main.invasionProgressMax != maxInvasionProgress && Main.netMode == NetmodeID.Server)
                {
                    ModPacket packer = FargowiltasSouls.Instance.GetPacket();
                    packer.Write((byte)FargowiltasSouls.PacketID.SyncInvasionMaxProgress);
                    packer.Write7BitEncodedInt(maxInvasionProgress);
                    packer.Send();
                    
                }
                Main.invasionProgressMax = maxInvasionProgress;
                bool journeyModeStopsSpawn = true;
                foreach (Player player in Main.ActivePlayers)
                {
                    if (!CreativePowerManager.Instance.GetPower<CreativePowers.SpawnRateSliderPerPlayerPower>().GetShouldDisableSpawnsFor(player.whoAmI))
                    {
                        journeyModeStopsSpawn = false;
                        break;
                    }
                }
                if (NPC.FindFirstNPC(NPCID.PirateShip) is int ship && ship == -1 && (float)Main.invasionProgress / Main.invasionProgressMax < 0.8f && !journeyModeStopsSpawn)
                {
                    NPC.NewNPC(new EntitySource_BossSpawn(Main.player[0]), Main.invasionX > Main.spawnTileX ? (Main.maxTilesX - 40) * 16  : 40 * 16, (int)(Main.spawnTileY - 100) * 16, NPCID.PirateShip, 0, 1);
                }
                
                else if (ship >= 0 && Main.invasionX != Main.spawnTileX)
                {
                    
                    Main.invasionX = Main.npc[ship].Center.X / 16;
                    if (Math.Abs(Main.invasionX - Main.spawnTileX)< 20) {
                        Main.invasionX = Main.spawnTileX;
                        MethodInfo? method = typeof(Main).GetMethod("InvasionWarning", FargoSoulsUtil.UniversalBindingFlags);
                        if (method != null) method.Invoke(null, null);
                        //Main.StartInvasion(InvasionID.PirateInvasion);
                    }
                }
                else if (ship == -1 && !NPC.AnyNPCs(NPCID.PirateCaptain) && !journeyModeStopsSpawn)
                {
                    Main.invasionSize = 0;
                    Main.invasionProgress = Main.invasionProgressMax;
                    Main.CheckInvasionProgressDisplay();
                    //Main.invasion
                }
            }
            base.PreUpdateInvasions();
        }
        
        public override void SaveWorldData(TagCompound tag)
        {
            if (Main.invasionType == InvasionID.PirateInvasion && FargoWorld.EternityMode)
            {
                if (NPC.FindFirstNPC(NPCID.PirateShip) is int i && i != -1)
                {
                    tag.Add("DutchmanPosition", Main.npc[i].Center);
                }else if (NPC.FindFirstNPC(NPCID.PirateCaptain) is int c && c != -1)
                {
                    tag.Add("CaptainPosition", Main.npc[c].Center);
                }
            }
            base.SaveWorldData(tag);
        }
        //necessary because globalnpcs havent loaded yet in loadworlddata, it would spawn a vanilla ai flying dutchman if done there
        public static int NPCToSpawn = -1;
        public static Vector2 LocationToSpawn = Vector2.Zero;
        public override void PostWorldLoad()
        {
            if (NPCToSpawn != -1)
            {
                NPC.NewNPCDirect(NPC.GetSource_NaturalSpawn(), (int)LocationToSpawn.X, (int)LocationToSpawn.Y, NPCToSpawn, ai0: 1);
            }
            base.PostWorldLoad();
        }
        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.ContainsKey("DutchmanPosition"))
            {
                LocationToSpawn = tag.Get<Vector2>("DutchmanPosition");
                NPCToSpawn = NPCID.PirateShip;
            }else if (tag.ContainsKey("CaptainPosition"))
            {
                LocationToSpawn = tag.Get<Vector2>("CaptainPosition");
                NPCToSpawn = NPCID.PirateCaptain;
            }
            base.LoadWorldData(tag);
        }
    }
}
