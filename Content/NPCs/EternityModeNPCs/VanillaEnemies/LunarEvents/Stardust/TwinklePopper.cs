using System;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class TwinklePopper : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustSpiderBig);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 1;
        }
        public override bool SafePreAI(NPC npc)
        {
            //effectively vanilla ai but it doesnt pause on hit or stop moving
            FargoSoulsUtil.FighterAI(npc, 2f, 4f, 0.05f, hitDoors: false, resetsShootingOnHit: false);
            if (npc.frame.Y == 114 && Timer <= 0)
            {
                Timer = 30;
                float num160 = Main.player[npc.target].position.X + (float)Main.player[npc.target].width * 0.5f - npc.Center.X;
                float num162 = Main.player[npc.target].position.Y + (float)Main.player[npc.target].height * 0.5f - npc.Center.Y - Math.Abs(num160) * 0.1f;
                num160 += (float)Main.rand.Next(-40, 41);
                num162 += (float)Main.rand.Next(-40, 41);
                float num163 = (float)Math.Sqrt(num160 * num160 + num162 * num162);
                npc.netUpdate = true;
                num163 = 4f / num163;
                num160 *= num163;
                num162 *= num163;
                int num168 = NPC.NewNPC(npc.GetSpawnSourceForNPCFromNPCAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.StardustSpiderSmall, npc.whoAmI);
                Main.npc[num168].velocity = new Vector2(num160, -6f + num162);
            }
            else Timer--;

            return false;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
