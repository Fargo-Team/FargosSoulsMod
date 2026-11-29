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
	public class Stargazer : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustSoldier);

        public int State;
        public int Timer;
        public int AttackCooldown;
        public int FrameOverride = 0;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
        public override bool SafePreAI(NPC npc)
        {
            switch (State)
            {
                case 0: // movement
                    {
                        FrameOverride = 0;
                        AttackCooldown--;
                        if (AttackCooldown <= 0 && npc.velocity.Y == 0)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && Math.Abs(npc.Center.X - p.Center.X) < 1000 && Math.Abs(npc.Center.Y - p.Center.Y) < 1000)
                            {
                                State = 1;
                                Timer = 0;
                                if (FargoSoulsUtil.HostCheck)
                                    AttackCooldown = Main.rand.Next(60 * 2, 60 * 5);
                                npc.netUpdate = true;
                                return false;
                            }
                        }
                        FargoSoulsUtil.FighterAI(npc, 4f, 10f, 0.2f);
                        return false;
                    }
                    return false;
                case 1: // attack
                    {
                        float time = 95f;
                        npc.velocity *= 0;
                        if (Timer == 0 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                        {
                            // projs
                            if (FargoSoulsUtil.HostCheck)
                            {
                                Vector2 dir = npc.DirectionTo(p.Center);
                                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, dir, ModContent.ProjectileType<StargazerLaser>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f, Main.myPlayer, ai1: npc.whoAmI);
                            }

                        }
                        if (Timer < time)
                        {
                            FrameOverride = 1;
                        }
                        else
                        {
                            Timer = 0;
                            State = 0;
                            npc.netUpdate = true;
                        }
                        Timer++;

                    }
                    return false;
            }
            return base.SafePreAI(npc);
        }
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (FrameOverride == 0)
                return;
            if (FrameOverride == 1)
                npc.frame.Y = 10 * frameHeight;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
