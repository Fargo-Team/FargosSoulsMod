using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class FlowInvader : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustJellyfishBig);

		public int State;
        public int Timer = 60 * 3;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {
                        Timer++;

                        if (Timer > 60 * 9)
                        {
                            Timer = 0;
                            npc.velocity.Y -= 5f;
                            if (NPC.CountNPCS(NPCID.StardustCellBig) < 3)
                            {
                                SoundEngine.PlaySound(SoundID.NPCDeath13, npc.Center);
                                NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Bottom.Y, NPCID.StardustCellBig);
                            }
                            
                        }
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
