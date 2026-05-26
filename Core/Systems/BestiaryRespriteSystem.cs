using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Systems
{
    public class BestiaryRespriteSystem : ModSystem
    {
        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.dedServ)
                return;
            List<int> type = [NPCID.EaterofWorldsHead, NPCID.WallofFlesh, NPCID.SkeletronPrime, NPCID.TheDestroyer, NPCID.Golem, NPCID.MoonLordCore];
            bool resprite = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            for (int i = 0; i < type.Count; i++)
            {
                bool golem = type[i] == NPCID.Golem;
                if (NPCID.Sets.NPCBestiaryDrawOffset[type[i]].CustomTexturePath == $"Terraria/Images/UI/Bestiary/NPCs/NPC_{type[i]}" && resprite)
                {
                    NPCID.Sets.NPCBestiaryDrawOffset[type[i]] = NPCID.Sets.NPCBestiaryDrawOffset[type[i]] with
                    {
                        CustomTexturePath = $"FargowiltasSouls/Assets/Textures/EModeResprites/BestiaryPortraits/NPC_{type[i]}" + (golem? $"_{WorldSavingSystem.DungeonBrickType}" : "")
                    };
                }

                if (NPCID.Sets.NPCBestiaryDrawOffset[type[i]].CustomTexturePath != $"Terraria/Images/UI/Bestiary/NPCs/NPC_{type[i]}" && !resprite)
                {
                    NPCID.Sets.NPCBestiaryDrawOffset[type[i]] = NPCID.Sets.NPCBestiaryDrawOffset[type[i]] with
                    {
                        CustomTexturePath = $"Terraria/Images/UI/Bestiary/NPCs/NPC_{type[i]}"
                    };
                }
            }
        }
    }
}
