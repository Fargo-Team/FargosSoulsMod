using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class MilkywayWeaver : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustWormHead);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            
            if (npc.ai[2] == 100 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && p.Distance(npc.Center) < 600)
            {
                SoundEngine.PlaySound(SoundID.Zombie47 with { Pitch = 0.5f }, npc.Center);
                State = 1;
                npc.netUpdate = true;
            }
            if (State == 1)
            {
                float telegraph = 60f;
                float charge = 30f;
                if (Timer < telegraph)
                {
                    npc.velocity *= 0.9f;
                }
                else if (Timer < telegraph + charge)
                {
                    if (npc.HasPlayerTarget && Main.player[npc.target] is Player p2 && p2.Alive())
                        npc.velocity += npc.DirectionTo(p2.Center) * 0.8f;
                }
                else
                {
                    State = 0;
                    Timer = 0;
                    npc.netUpdate = true;
                    return;
                }
                Timer++;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
