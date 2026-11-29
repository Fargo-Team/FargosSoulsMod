using Daybreak.Common.Mathematics;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
	public class Vortexian : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.VortexSoldier);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {
                        if (Timer > 140)
                        {
                            State = 1;
                            Timer = 0;
                            break;
                        }
                        Timer++;
                    }
                    break;
                case 1: // laser
                    {
                        npc.velocity.X *= 0.1f;
                        if (Timer == 10 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                        {
                            if (FargoSoulsUtil.HostCheck)
                            {
                                Vector2 dir = npc.Top.DirectionTo(p.Center);
                                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Top, dir, ModContent.ProjectileType<VortexianLaser>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f, Main.myPlayer, ai1: npc.whoAmI);
                            }
                        }
                        if (Timer > 100)
                        {
                            State = 0;
                            Timer = Main.rand.Next(-100, 0);

                                break;
                            }
                        Timer++;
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
