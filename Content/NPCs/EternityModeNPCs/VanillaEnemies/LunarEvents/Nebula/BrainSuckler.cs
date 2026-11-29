using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Nebula
{
	public class BrainSuckler : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.NebulaHeadcrab);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 1;
        }
        public override bool SafePreAI(NPC npc)
        {
            npc.noTileCollide = true;
            switch (State)
            {
                case 0: // movement
                    {

                        if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                        {
                            Vector2 targetPos = p.Center - Vector2.UnitY * 250f;

                            Vector2 newVel = npc.velocity;
                            newVel.Y = MathHelper.Lerp(newVel.Y, (targetPos.Y - npc.Center.Y) * 0.08f, 0.14f);
                            newVel.Y = MathHelper.Clamp(newVel.Y, -10, 10);
                            float xDiff = targetPos.X - npc.Center.X;
                            newVel.X += Math.Sign(xDiff) * 0.5f;
                            newVel.X = MathHelper.Clamp(newVel.X, -10, 10);
                            npc.velocity = Vector2.Lerp(npc.velocity, newVel, 0.5f);

                            Timer++;

                            if (Timer > 60 && Main.rand.NextBool(5) && Math.Abs(npc.Center.X - p.Center.X) < 50f)
                            {
                                SoundEngine.PlaySound(SoundID.Zombie47 with { Pitch = 0.5f }, npc.Center);
                                npc.velocity -= npc.DirectionTo(p.Center) * 10f;
                                Timer = 0;
                                State = 1;
                                npc.netUpdate = true;
                                return false;
                            }
                        }


                    }
                    return true;
                case 1: // attack
                    {
                        // first of all, replicate grab AI
                        if (npc.HasPlayerTarget)
                        {
                            if (!Collision.CanHit(npc.Center, 1, 1, Main.player[npc.target].Center, 1, 1))
                            {
                                npc.ai[0] = 0f;
                                npc.ai[1] = 0f;
                            }

                            var dif = Main.player[npc.target].Top - npc.Center;

                            float difLength = dif.Length();

                            if (difLength < 40f && Main.player[npc.target].active && !Main.player[npc.target].dead)
                            {
                                bool flag83 = true;
                                for (int num1357 = 0; num1357 < 200; num1357++)
                                {
                                    NPC nPC10 = Main.npc[num1357];
                                    if (nPC10.active && nPC10.type == npc.type && nPC10.ai[0] == 5f && nPC10.target == npc.target)
                                    {
                                        flag83 = false;
                                        break;
                                    }
                                }

                                if (flag83)
                                {
                                    if (npc.ai[0] == 5) // grabbed
                                    {
                                        npc.Center = Main.player[npc.target].Top;
                                        npc.velocity = Vector2.Zero;
                                        npc.ai[0] = 5f;
                                        npc.ai[1] = 0f;
                                        State = 0;
                                        Timer = 0;
                                        npc.netUpdate = true;
                                        return true;
                                    }

                                }
                            }
                        }
                        float startTime = 10f;
                        float chargeTime = 60f;
                        float midTime = 10f;
                        float endTime = 30f;
                        if (Timer < chargeTime)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                            {
                                Vector2 der = npc.DirectionTo(p.Center);
                                float dif = FargoSoulsUtil.RotationDifference(npc.rotation.ToRotationVector2(), der.RotatedBy(-MathHelper.PiOver2));
                                npc.rotation += dif * 0.1f;
                                if (Timer < startTime)
                                {
                                    npc.velocity *= 0.9f;
                                    if (Timer % 3 == 0)
                                    {
                                        SparkParticleEmitter.SpawnSparkWithBloom(new()
                                        {
                                            SpawnPosition = npc.Center - der * npc.width * 0.3f,
                                            Velocity = -der.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(5f, 10f),
                                            DrawColor = Color.LightPink,
                                            Scale = new(1f, 1f * 1f),
                                            Lifetime = 35
                                        }, Color.White);
                                    }

                                }
                                else
                                    npc.velocity += npc.DirectionTo(p.Center) * 0.6f;
                            }
                        }
                        else if (Timer < chargeTime + midTime)
                        {
                            npc.velocity *= 0.8f;
                        }
                        else if (Timer < chargeTime + midTime + endTime)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                            {
                                npc.velocity.Y -= 0.5f;
                                npc.velocity.X += Math.Sign(npc.Center.X - p.Center.X) * 0.4f;
                                npc.velocity *= 0.98f;
                            }
                            float dif = FargoSoulsUtil.RotationDifference(npc.rotation.ToRotationVector2(), (npc.velocity.X * 0.1f).ToRotationVector2());
                            npc.rotation += dif * 0.2f;
                        }
                        else
                        {
                            State = 0;
                            Timer = 0;
                            npc.netUpdate = true;
                            return false;
                        }
                        Timer++;
                    }
                    return false;
            }

            return true;
        }
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            return true;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
