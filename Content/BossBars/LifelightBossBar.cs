using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.BossBars
{
    public class LifelightBossBar : ModBossBar
    {
        public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
        {
            int headTextureIndex = npc.GetBossHeadTextureIndex();
            if (headTextureIndex == -1)
                headTextureIndex = NPCID.Sets.BossHeadTextures[npc.type];

            Texture2D icon = TextureAssets.NpcHeadBoss[headTextureIndex].Value;
            drawParams.IconTexture = icon;
            drawParams.IconFrame = icon.Frame();

            return true;
        }
    }
}
