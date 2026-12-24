using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
	public class StormDiver : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.VortexRifleman);

		public int State;
		public int Timer;
        public float ArmRotation;
        public int SlashCooldown;
        public int LockedDirection;

        public float SwordScale;
        public bool soundCheck;

        public int Counter = 0;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 5;
            npc.knockBackResist *= 0;
            npc.npcSlots = 3;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
			npc.ai[3] = -100; // disable vanilla attack
            if (SlashCooldown > 0)
                SlashCooldown--;
            bool SlashCheck()
            {
                if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                {
                    if (SlashCooldown <= 0 && npc.Distance(p.Center) < 240)
                    {
                        SlashCooldown = 60 * 6;

                        State = 3;
                        Timer = 0;
                        npc.netUpdate = true;
                        NetSync(npc);
                        return true;
                    }
                }
                return false;
            }
			switch (State)
			{
				case 0: // vanilla
					{
                        if (SlashCheck())
                            break;
						if (Timer > 40 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && npc.DistanceSQ(p.Center) < 900 * 900)
						{
							State = 1;
							Timer = 0;
							npc.netUpdate = true;
							NetSync(npc);
							break;
						}
						Timer++;
					}
					break;
				case 1: // shotgun attack; common
					{
						int telegraphTime = 60;
						int delayTime = 40;
						if (Timer < telegraphTime)
						{
							npc.ai[3] = 1 + (Timer / (float)telegraphTime) * 18f;

                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                            {
                                var desiredPos = p.Center + Vector2.UnitX * p.DirectionTo(npc.Center).X.NonZeroSign() * 350;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 1.5f, 1.5f);
                            }
                        }
						if (Timer == telegraphTime)
						{
							SoundEngine.PlaySound(SoundID.Item36, npc.Center);
							if (FargoSoulsUtil.HostCheck)
							{
								float offset = Main.rand.NextFloat(-0.3f, 0.3f);
								for (int i = 0; i < 4; i++)
								{
									float angle = (i - 1.5f - offset) * MathHelper.PiOver2 * 0.2f;
									angle += Main.rand.NextFloat(-1, 1) * MathHelper.PiOver2 * 0.08f;

									Vector2 vel = (Vector2.UnitX * npc.direction).RotatedBy(angle);
									vel *= 3f;

									int dmg = npc.GetAttackDamage_ForProjectiles(75f, 50f);
									Vector2 projectilePos = npc.Center + new Vector2(npc.direction * 30, 2f);
									for (int num119 = 0; num119 < 4; num119++)
									{
										Projectile.NewProjectile(npc.GetSource_FromThis(), projectilePos, vel, ModContent.ProjectileType<StormDiverShot>(), dmg, 1f, Main.myPlayer);
									}
								}
							}
                            npc.velocity.X -= npc.direction * 9;

                        }
                        if (Timer > telegraphTime + 30)
                            if (SlashCheck())
                                break;

						if (Timer >= telegraphTime + delayTime)
						{
							State = 1;
							if (Counter != 0 || Main.rand.NextBool(1, 3))
                            {
                                State = 2;
                                Counter = 0;
                            }
                            else
                                Counter++;
                            Timer = 0;
							npc.netUpdate = true;
							NetSync(npc);
							break;
						}
						Timer++;

					}
					break;
				case 2: // charged shot; random trigger
					{
						int telegraphTime = 60;
						int delayTime = 40;

                        var glowColor = Color.Lerp(Color.Cyan, Color.Lime, 0.35f);

                        if (Timer == 0)
                        {
                            Vector2 projectilePos = npc.Center + new Vector2(30, -2f);
                            StormDiverBallParticle.Spawn(npc.Center, npc, projectilePos - npc.Center, glowColor * 2f, Vector2.One * 3, 0.2f, 0.1f, telegraphTime, true, Color.White * 2f);
                        }
                        /*
						if (Timer < telegraphTime)
						{
							for (int i = 0; i < 12; i++)
							{
								Vector2 projectilePos = npc.Center + new Vector2(npc.direction * 30, 2f);
								var d = Dust.NewDustPerfect(projectilePos + Main.rand.NextVector2Circular(30, 30), DustID.Vortex, Vector2.Zero);
								d.noGravity = true;
							}
						}
                        */

                        if (Timer < telegraphTime)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                            {
                                var desiredPos = p.Center + Vector2.UnitX * p.DirectionTo(npc.Center).X.NonZeroSign() * 600;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 1.5f, 1.5f);
                            }
                        }

						if (Timer == telegraphTime)
						{
							SoundEngine.PlaySound(SoundID.Item38, npc.Center);
                            Vector2 projectilePos = npc.Center + new Vector2(npc.direction * 30, 2f);
                            if (FargoSoulsUtil.HostCheck)
							{
								Vector2 vel = (Vector2.UnitX * npc.direction);
								vel *= 40f;

								int dmg = npc.GetAttackDamage_ForProjectiles(75f, 50f);
							
								Projectile.NewProjectile(npc.GetSource_FromThis(), projectilePos - Vector2.UnitX * npc.direction * 60, vel, ModContent.ProjectileType<StormDiverChargedShot>(), dmg, 1f, Main.myPlayer);
							}

                            Vector2 direction = Vector2.UnitX * npc.direction;
                            EdgeRingParticle.Spawn(projectilePos, Vector2.Zero, glowColor, 15, new(0.7f, 2.5f), direction.ToRotation(), 1.06f);
                            /*int dusts = 300;
                            for (int i = 0; i < dusts; i++)
                            {
                                Vector2 direction = Vector2.UnitX * npc.direction;
                                Vector2 perpendicular = direction.RotatedBy(MathHelper.PiOver2);

                                float angle = i * MathHelper.TwoPi / dusts;

                                Vector2 vel = direction * MathF.Cos(angle) * 0.35f
                                            + perpendicular * MathF.Sin(angle);

                                vel *= 5.5f;

                                ScorchParticle.Spawn(projectilePos + vel * 5, vel, glowColor, 15, 0.5f, false);
                            }*/

                            npc.velocity.X -= npc.direction * 12;
						}
                        if (Timer > telegraphTime + 30)
                            if (SlashCheck())
                                break;
                        if (Timer >= telegraphTime + delayTime)
						{
							State = 0;
							Timer = 0;
							npc.netUpdate = true;
							NetSync(npc);
							break;
						}
						Timer++;
					}
					break;
				case 3: // energy sword; cancels into this whenever you're close; cooldown
                    float windupTime = 50;
                    float windupDelay = windupTime - 30;
                    float slashTime = 28;
                    float endlagTime = 40;

                    float upRot = -0.9f;
                    float downRot = 1.7f;

                    if (LockedDirection != 0)
                        npc.direction = LockedDirection;

                    if (Timer < windupTime)
                    {
                        if (Timer < 5)
                            LockedDirection = npc.direction;

                        float windupAnim = windupTime - windupDelay;
                        float lerper = Timer / windupAnim;
                        lerper = Math.Min(lerper, 1);

                        SwordScale = lerper;

                        ArmRotation = MathHelper.Lerp(0f, MathHelper.PiOver2 * upRot, MathF.Pow(lerper, 0.5f));

                        if (Timer < windupTime - 12)
                        {
                            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                            {
                                var desiredPos = p.Center + Vector2.UnitX * p.DirectionTo(npc.Center).X.NonZeroSign() * 200 - Vector2.UnitY * 40;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 0.5f, 0.5f);
                            }
                        }
                        else
                        {
                            npc.velocity = new Vector2(npc.direction, 0.6f) * 2;
                        }

                    }
                    else if (Timer < windupTime + slashTime + endlagTime)
                    {
                        float lerper = (Timer - windupTime) / slashTime;
                        lerper = Math.Min(lerper, 1);
                        float oldRot = ArmRotation;
                        if (Timer <= windupTime + slashTime)
                            ArmRotation = MathHelper.Lerp(MathHelper.PiOver2 * upRot, MathHelper.PiOver2 * downRot, SmootherStep(0, 1, lerper));

                        if (ArmRotation != oldRot && lerper > 0.2f && lerper < 0.8f)
                        {
                            float offset = npc.frame.Y > npc.frame.Height * 9 || npc.frame.Y < npc.frame.Height * 2 ? -10 : 0;
                            Vector2 armOrigin = new(4f, 0f);
                            armOrigin.X *= npc.direction;
                            Vector2 armOffset = armOrigin;
                            armOffset += new Vector2(npc.direction * -14, 5 + offset) * npc.scale;

                            var glowColor = Color.Lerp(Color.Cyan, Color.Lime, 0.35f);
                            int parts = 2;
                            for (int i = 0; i < parts; i++)
                            {
                                float partLerper = (float)i / parts;

                                float dir = MathHelper.Lerp(oldRot, ArmRotation, partLerper);
                                Vector2 oldPos = npc.oldPosition + npc.Size / 2;
                                Vector2 center = Vector2.Lerp(oldPos, npc.Center, partLerper);
                                dir = npc.rotation + dir * npc.direction;

                                Vector2 armPos = center + armOffset;

                                Vector2 pos = armPos + dir.ToRotationVector2() * SwordLength * 0.88f * npc.direction;
                                float rot = pos.AngleTo(oldPos) + MathHelper.PiOver2;
                                ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = rot.ToRotationVector2() * 0.001f, Rotation = rot, Lifetime = 4, DrawColor = Color.Lerp(glowColor, Color.DarkBlue, 0.5f), Scale = new(0.4f, 1.2f) };
                                SparkParticleEmitter.SpawnSpark(p);
                                //ScorchParticle.Spawn(pos, Vector2.Zero, glowColor, 4, 2f, false);
                            }

                            Vector2 laserStart = npc.Center + armOffset;
                            Vector2 laserAngle = (npc.rotation + ArmRotation * npc.direction).ToRotationVector2();

                            foreach (var player in Main.ActivePlayers)
                            {
                                float num6 = 0f;
                                if (Collision.CheckAABBvLineCollision(player.position, player.Size, laserStart, laserStart + laserAngle * SwordLength * npc.direction, 20f, ref num6))
                                {
                                    player.Hurt(PlayerDeathReason.ByNPC(npc.whoAmI), npc.damage, npc.DirectionTo(player.Center).X.NonZeroSign(), false, false, false, -1, npc.IsDamageDodgeable());
                                }
                                
                            }
                        }

                        if (lerper > 0.4f && !soundCheck)
                        {
                            SoundEngine.PlaySound(SoundID.Item15, npc.Center);
                            soundCheck = true;
                        }
                        if (Timer >= windupTime + slashTime)
                        {
                            SwordScale -= 0.1f;
                            SwordScale = Math.Max(SwordScale, 0);
                        }

                        if (SwordScale <= 0)
                        {
                            ArmRotation *= 0.8f;
                        }
                            
                        if (Timer < windupTime + slashTime)
                        {
                            npc.velocity = new Vector2(npc.direction * 2.2f, 0.6f) * 6;
                        }
                        
                    }
                    else
                    {
                        State = 0;
                        Timer = 0;
                        ArmRotation = 0;
                        LockedDirection = 0;
                        SwordScale = 0;
                        soundCheck = false;
                        npc.netUpdate = true;
                        NetSync(npc);
                        break;
                    }
                    Timer++;
                    break;
			}
		}
        float SmootherStep(float edge0, float edge1, float x)
        {
            x = MathHelper.Clamp(x, 0, 1);

            return MathHelper.Lerp(edge0, edge1, x * x * x * (x * (6.0f * x - 15.0f) + 10.0f));
        }
        public float SwordLength => 300 * SwordScale;
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = 20f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            var baseColor = Color.Lerp(Color.Cyan, Color.Lime, 0.85f);
            baseColor = Color.Lerp(baseColor, Color.DarkBlue, 0.2f + completionRatio);
            float threshold = 0.3f;
            if (completionRatio < threshold)
                baseColor = Color.Lerp(Color.White, baseColor, completionRatio / threshold);
            var color = Color.Lerp(baseColor, Color.Transparent, 0f) * 2f;
            return color;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.VortexShotTrail.Parameters> Shader;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (ArmRotation != 0)
            {
                Texture2D bodytexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.StormDiver_Armless.Asset.Value;
                Texture2D armtexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.StormDiver_Arm.Asset.Value;

                Texture2D bodytextureglow = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.StormDiver_Armless_glow.Asset.Value;
                Texture2D armtextureglow = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.StormDiver_Arm_glow.Asset.Value;

                Vector2 drawPos = npc.Center - screenPos + Vector2.UnitY * npc.gfxOffY + Vector2.UnitY * -3; // i don't know man. vanilla one is drawn like this
                SpriteEffects spriteEffects = npc.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                Vector2 origin = npc.frame.Size() / 2;

                // from vanilla
                Vector2 vector60 = npc.Bottom - screenPos + new Vector2((float)(-TextureAssets.Npc[npc.type].Width()) * npc.scale / 2f + origin.X * npc.scale, (float)(-TextureAssets.Npc[npc.type].Height()) * npc.scale / (float)Main.npcFrameCount[npc.type] + 4f + origin.Y * npc.scale);

                spriteBatch.Draw(bodytexture, vector60, npc.frame, npc.GetRealDrawColor(drawColor), npc.rotation, origin, npc.scale, spriteEffects, 0f);
                spriteBatch.Draw(bodytextureglow, vector60, npc.frame, new Microsoft.Xna.Framework.Color(128 - npc.alpha / 2, 128 - npc.alpha / 2, 128 - npc.alpha / 2, 0), npc.rotation, origin, npc.scale, spriteEffects, 0f);

                float offset = npc.frame.Y > npc.frame.Height * 9 || npc.frame.Y < npc.frame.Height * 2 ? -10 : 0;
                float armRot = npc.rotation + npc.direction * ArmRotation;
                Vector2 armPos = vector60 + new Vector2(npc.direction * -14, 5 + offset) * npc.scale;

                Vector2 armOrigin = new(4f, 0f);
                armOrigin.X *= npc.direction;
                armPos += armOrigin;

                armOrigin.X += npc.direction < 0 ? armtexture.Width : 0;

                spriteBatch.Draw(armtexture, armPos, null, drawColor, armRot, armOrigin, npc.scale, spriteEffects, 0f);
                spriteBatch.Draw(armtextureglow, armPos, null, new Microsoft.Xna.Framework.Color(128 - npc.alpha / 2, 128 - npc.alpha / 2, 128 - npc.alpha / 2, 0), armRot, armOrigin, npc.scale, spriteEffects, 0f);

                if (SwordScale != 0)
                {
                    Vector2 basePos = armPos + screenPos;
                    Vector2 dir = armRot.ToRotationVector2();

                    // make laser points
                    List<Vector2> list = new List<Vector2>();
                    int points = 12;
                    for (int i = 0; i < points; i++)
                    {
                        list.Add(Vector2.Lerp(basePos, basePos + dir * SwordLength * 1.00f * npc.direction, (float)i / ((float)points - 1f)));
                    }

                    Shader ??= ShaderEffect.Trails.VortexShotTrail.CreateAutoloadPass();
                    Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

                    Shader.Apply();

                    Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                    Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
                    Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
                    Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

                    FargoSoulsUtil.RenderTrail(list.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 20);

                }
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
}
