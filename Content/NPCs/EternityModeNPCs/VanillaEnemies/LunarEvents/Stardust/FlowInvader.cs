using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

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

                    }
                    break;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}

    public class FlowInvaderMinion : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.type == ProjectileID.StardustJellyfishSmall;
        public override bool PreAI(Projectile projectile)
        {
            if (projectile.ai[0] >= 210) //has been shot
            {
                if (projectile.ai[0] == 211)
                    projectile.velocity *= 0.8f;

                Player target = Main.player[Player.FindClosest(projectile.position, projectile.width, projectile.height)];
                if (target != null && target.Alive() && target.Distance(projectile.Center) > 16 * 3 && target.Distance(projectile.Center) < 16 * 60)
                {
                    projectile.velocity = projectile.velocity.RotateTowards(projectile.AngleTo(target.oldPosition + target.Size / 2), projectile.ai[0] < 270 ? 0.025f : 0.01f);
                    if (target.Distance(projectile.Center) < 16 * 8)
                        projectile.ai[0] = 300;
                }
                if ((projectile.ai[0] >= 300 && projectile.ai[0] < 600))
                    projectile.velocity *= 1.02f;
            }

            return base.PreAI(projectile);
        }
    }
}
