using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
	public class Corite : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarCorite);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {

                    }
                    break;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
