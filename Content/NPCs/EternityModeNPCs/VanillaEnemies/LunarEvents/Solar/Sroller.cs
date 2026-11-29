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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
	public class Sroller : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SolarSroller);

		public int State;
		public int Timer;
        public float ChargeupRatio = 0f;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            if (ChargeupRatio > 0)
                ChargeupRatio -= 1f / 120;
            else
                ChargeupRatio = 0;
            switch (State)
            {
                case 0: // vanilla
                    {
                        if (npc.ai[0] == 1) // telegraph state
                        {
                            if (npc.ai[1] > 28)
                            {
                                npc.ai[1] = 28;

                                Timer++;
                                ChargeupRatio = Timer / 30f;
                                if (Timer > 30)
                                {
                                    npc.ai[1] = 30;
                                    Timer = 0;
                                }
                            }

                        }
                        if (npc.ai[0] == 6) // jump state
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player target && target.Alive())
                            {
                                if (target.Top.Y > npc.Bottom.Y && !Collision.SolidTiles(npc.position + npc.velocity, npc.width, npc.height))
                                {
                                    npc.noTileCollide = true;
                                }
                                else
                                    npc.noTileCollide = false;
                                if (npc.ai[1] == 1) // the frame it jumps
                                {
                                    // modify velocity

                                    #region Mortar Tech
                                    Vector2 startPos = npc.Center;
                                    float terminalVelocity = 12f;
                                    if (target.Center.Y > npc.Center.Y - 200)
                                    {
                                        npc.ai[2] = 3; // set bounces
                                        terminalVelocity = 4f;
                                    }
                                    else
                                        npc.ai[2] = 1;

                                        float yVelocity = -terminalVelocity;
                                    if (target.Center.Y < startPos.Y)
                                    {
                                        yVelocity += (target.Center.Y - startPos.Y) / 48f;
                                    }

                                    float gravity = npc.gravity;
                                    float xDiff = target.Center.X + target.velocity.X * 20f - startPos.X;
                                    float yDiff = target.Center.Y - startPos.Y;
                                    float sqrt = yVelocity * yVelocity + 2 * gravity * yDiff;
                                    if (sqrt < 0)
                                    {
                                        sqrt = 1;
                                    }
                                    float time = (-yVelocity + MathF.Sqrt(sqrt)) / -gravity;
                                    float x = xDiff / time;
                                    int rand = 1;
                                    float factor = 0.1f;
                                    float randX = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                    float randY = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                    Vector2 velocity = new(-x + randX, yVelocity + randY);
                                    #endregion Mortar Tech
                                    npc.velocity = velocity;

                                    npc.velocity.X = MathHelper.Clamp(npc.velocity.X, -17, 17);

                                    
                                }
                            }
                        }
                    }
                    break;
            }
		}
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            if (npc.ai[0] == 6)
            {
                if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && p.Top.Y > npc.Bottom.Y)
                {
                    return true;
                }
            }
            return base.CanFallThroughPlatforms(npc);
        }
        public override void Load()
        {
            base.Load();
            On_NPC.Collision_MoveSolarSroller += Collision_MoveSolarSroller;
        }
        private static void Collision_MoveSolarSroller(On_NPC.orig_Collision_MoveSolarSroller orig, NPC npc, bool fall, Vector2 cPosition, int cWidth, int cHeight)
        {
            if (npc.ai[0] == 6)
            {
                if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive() && p.Top.Y > npc.Bottom.Y)
                {
                    fall = true;
                    return;
                }
            }
            orig(npc, fall, cPosition, cWidth, cHeight);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (ChargeupRatio > 0)
            {
                FargoSoulsUtil.DrawGlow(TextureAssets.Npc[npc.type], npc.Center - Vector2.UnitY * npc.scale * 6 + Main.rand.NextVector2Circular(ChargeupRatio * 2f, ChargeupRatio * 2f), npc.rotation, npc.scale, Color.OrangeRed, ChargeupRatio * 6f, true, npc.frame, npc.frame.Size() / 2, -npc.spriteDirection);
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
