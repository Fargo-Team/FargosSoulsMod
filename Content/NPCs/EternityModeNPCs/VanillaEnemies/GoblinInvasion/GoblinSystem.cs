using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinSystem : ModSystem
    {
        public override void PreUpdateInvasions()
        {
            //get rid of this to re enable abom cage
            return;
            //WorldSavingSystem.HaveForcedAbomFromGoblins = false;
            //Main.NewText(Main.invasionProgress);
            if (Main.invasionType == InvasionID.GoblinArmy && !WorldSavingSystem.HaveForcedAbomFromGoblins && !NPC.AnyNPCs(ModContent.NPCType<ReleasedAbom>()))
            {

                if (Main.invasionProgress >= 119)
                {
                    Main.invasionSize = 1;
                    Main.invasionProgress = 119;
                    if (!NPC.AnyNPCs(ModContent.NPCType<AbomCage>()))
                    {
                        NPC.SpawnOnPlayer(0, ModContent.NPCType<AbomCage>());
                        int c = NPC.FindFirstNPC(ModContent.NPCType<AbomCage>());
                        if (c >= 0)
                        {
                            NPC cage = Main.npc[c];
                            NPC.NewNPC(cage.GetSource_FromAI(), (int)cage.Center.X, (int)cage.Center.Y, NPCID.GoblinWarrior);
                        }
                    }
                }

            }
        }
        public override void PostUpdateInvasions()
        {
            
            base.PostUpdateInvasions();
        }
    }
}
