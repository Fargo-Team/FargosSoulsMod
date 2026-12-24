using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell
{
    public class Demons : EModeNPCBehaviour
    {
        private static Vector4[] FireTrailPalette_Default => [Color.OrangeRed.ToVector4(), Color.Orange.ToVector4(), Color.Orange.ToVector4(), Color.Yellow.ToVector4(), Color.LightYellow.ToVector4()];
        private static Vector4[] FireTrailPalette_Shadowflame => [new Color(68, 1, 130).ToVector4(), new Color(87, 8, 161).ToVector4(), new Color(87, 8, 161).ToVector4(), new Color(102, 18, 181).ToVector4(), new Color(113, 24, 196).ToVector4()];
        private static Asset<Texture2D> EyeGlintStarTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.BigSparkle.Asset;

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Demon,
            NPCID.VoodooDemon,
            NPCID.RedDevil
        );

        public int Counter;
        public float Angle;
        public float FireballTrailScale;
        public float FireballTrailOpacity;
        public float EyeGlintIntensity;

        public override void SetDefaults(NPC npc)
        {
            NPCID.Sets.TrailCacheLength[NPCID.Demon] = 10;
            NPCID.Sets.TrailCacheLength[NPCID.VoodooDemon] = 10;

            if (npc.type == NPCID.RedDevil)
            {
                if (npc.knockBackResist > 0.2f)
                    npc.knockBackResist = 0.2f;
                if (npc.lifeMax < 800)
                    npc.lifeMax = 800;
            }
            else
            {
                if (NPC.downedMechBossAny)
                {
                    if (npc.lifeMax < 550)
                        npc.lifeMax = 550;
                }
                else
                {
                    if (npc.lifeMax < 200)
                        npc.lifeMax = 200;
                }
            }
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(Angle);
            binaryWriter.Write(Counter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Angle = binaryReader.ReadSingle();
            Counter = binaryReader.ReadInt32();
        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);


            if (npc.type == NPCID.Demon)
            {
                int hordeAmt = Main.rand.Next(5) + 1;
                if (!Main.hardMode)
                    hordeAmt = 2;

                if (Main.rand.NextBool(4) && npc.FargoSouls().CanHordeSplit)
                    EModeGlobalNPC.Horde(npc, hordeAmt);
            }
        }
        public override bool SafePreAI(NPC npc)
        {
            bool lineOfSight = npc.HasPlayerTarget && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0);

            if (npc.type == NPCID.Demon || npc.type == NPCID.VoodooDemon)
            {
                for (int i = npc.oldPos.Length - 1; i > 0; i--)
                    npc.oldPos[i] = npc.oldPos[i - 1];
                npc.oldPos[0] = npc.position + npc.netOffset;

                if (npc.HasPlayerTarget && Main.hardMode)
                {
                    npc.noTileCollide = !lineOfSight;
                }
                if (npc.ai[0] == 295f && Counter == 0 && npc.HasPlayerTarget && Main.player[npc.target].Distance(npc.Center) < 800 && lineOfSight && !Main.player[npc.target].npcTypeNoAggro[npc.type])
                {
                    Counter = -1;
                    npc.netUpdate = true;
                }
                if (Counter < 0) // dash attack
                {
                    if (!npc.HasPlayerTarget)
                    {
                        Counter = 0;
                        npc.netUpdate = true;
                    }
                    Counter--;
                    npc.knockBackResist = 0f;

                    int timer = -Counter;

                    int windupTime = 90;
                    int chargeTime = 35 + 15;
                    int endTime = 10;
                    if (timer < windupTime) // windup
                    {
                        UpdateFireballTrail(0.18f, 0.18f);
                        UpdateEyeGlint(0.18f);

                        int dustAmt = Main.rand.Next(1, 3);
                        for (int i = 0; i < dustAmt; i++)
                        {
                            Vector2 pos = npc.Center + (Main.rand.NextVector2Circular(npc.width, npc.height) * 0.5f);
                            Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: npc.scale * Main.rand.NextFloat(1.8f, 2.4f));
                            d.velocity -= npc.velocity * 0.3f;
                            d.noGravity = true;
                            if (Main.rand.NextBool(3))
                            {
                                d = Dust.NewDustPerfect(pos, DustID.Smoke, newColor: new Color(120, 120, 120), Alpha: 100, Scale: npc.scale * Main.rand.NextFloat(0.8f, 1.8f));
                                d.velocity -= npc.velocity * 0.52f;
                                d.noGravity = true;
                            }
                        }

                        Vector2 angle = Main.player[npc.target].DirectionTo(npc.Center).X.NonZeroSign() * Vector2.UnitX; //.RotatedBy(Angle);
                        npc.spriteDirection = npc.direction = -angle.X.NonZeroSign();
                        if (timer < windupTime - chargeTime)
                        {
                            Vector2 windupPos = Main.player[npc.target].Center + angle * 250;
                            float maxSpeed = 18f;
                            float accel = 0.3f;
                            float decel = 0.5f;
                            float resistance = npc.velocity.Length() * accel / maxSpeed;
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, windupPos, npc.velocity, accel - resistance, decel + resistance);
                        }
                        else if (timer == windupTime - chargeTime)
                        {
                            SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.25f }, npc.Center);
                            npc.velocity *= 0;
                        }
                        else
                        {
                            npc.velocity.X += npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign() * 0.7f;
                            npc.velocity.Y += Math.Sign(Main.player[npc.target].Center.Y - npc.Center.Y) * 0.15f;
                            npc.noGravity = true;
                        }
                    }
                    else if (timer < windupTime + endTime) // dash end
                    {
                        npc.velocity *= 0.85f;
                    }
                    else
                    {
                        Counter = 0;
                        npc.ai[0] = 296f;
                        npc.netUpdate = true;
                    }
                    return false;
                }
                else
                {
                    npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                    UpdateFireballTrail(0.07f, 0.07f, 0f, 0f);
                    UpdateEyeGlint(0.12f, 0f);
                }
            }
            else if (npc.type == NPCID.RedDevil)
            {
                if (npc.HasPlayerTarget)
                {
                    npc.noTileCollide = !lineOfSight;
                }
                npc.defense = npc.defDefense;

                int attackDelay = 60 * 4;
                int artilleryWindup = 70;
                int artilleryTelegraph = 40;
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                Counter++;
                if (Counter > attackDelay && Counter < attackDelay + artilleryWindup)
                {
                    npc.knockBackResist = 0f;
                    Vector2 windupPos = Main.player[npc.target].Center + Vector2.UnitX * Main.player[npc.target].DirectionTo(npc.Center).X.NonZeroSign() * 450;
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, windupPos, npc.velocity, 0.8f, 0.8f);
                    npc.direction = npc.spriteDirection = npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign();
                    if (Counter > attackDelay + artilleryWindup - artilleryTelegraph)
                    {
                        // dust
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 vel = new Vector2(npc.direction, -1.7f) * 9;
                            vel.X += Main.rand.NextFloat(-1, 1) * 4f;
                            vel.Y -= Main.rand.NextFloat(0, 1) * 6f;
                            vel *= 2;
                            vel += npc.velocity;
                            int d = Dust.NewDust(npc.Center + vel, 10, 10, DustID.Torch, vel.X, vel.Y, Scale: 2f);
                            Main.dust[d].noGravity = true;
                        }
                    }
                    return false;
                }
                else if (Counter >= attackDelay + artilleryWindup)
                {
                    Counter = 0;
                    // fireballs
                    SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.25f }, npc.Center);
                    npc.velocity.X = npc.direction * 3;
                    npc.velocity.Y = 1.5f;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 vel = new Vector2(npc.direction, -1.7f) * 9;
                            vel.X += Main.rand.NextFloat(-1, 1) * 1.4f;
                            vel.Y -= Main.rand.NextFloat(0, 1) * 3.7f;
                            vel.X += (i - 1) * 5;
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + vel * 2, vel, ModContent.ProjectileType<DemonFireball>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f);
                        }
                    }
                }
            }

            /*if (npc.type == NPCID.VoodooDemon) //can ignite itself to burn up its doll
            {
                const int dollBurningTime = 600;

                if (npc.lavaWet && npc.HasValidTarget
                    && (npc.DirectionTo(Main.player[npc.target].Center).X < 450 || Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)))
                {
                    npc.buffImmune[BuffID.OnFire] = false;
                    npc.buffImmune[BuffID.OnFire3] = false;
                    npc.AddBuff(BuffID.OnFire, dollBurningTime + 60);
                }

                if (npc.onFire || npc.onFire3)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = 0.5f }, npc.Center);

                    for (int i = 0; i < 3; i++) //NOTICE ME
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch, 0f, 0f, 0, default, (float)Counter / dollBurningTime * 3f);
                        Main.dust[d].noGravity = !Main.rand.NextBool(5);
                        Main.dust[d].noLight = true;
                        Main.dust[d].velocity *= Main.rand.NextFloat(12f);
                    }

                    if (++Counter > dollBurningTime) //doll fully burned up
                    {
                        npc.Transform(NPCID.Demon);

                        int guide = NPC.FindFirstNPC(NPCID.Guide);
                        if (guide != -1 && Main.npc[guide].active && FargoSoulsUtil.HostCheck)
                        {
                            Main.npc[guide].SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);

                            int p = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();
                            if (p != -1)
                            {
                                for (int i = 0; i < 8; i++)
                                {
                                    int npcType = Main.rand.NextBool() ? NPCID.LeechHead : NPCID.TheHungryII;

                                    FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, npcType,
                                        velocity: new Vector2(Main.rand.NextFloat(-5, 5) * 2, Main.rand.NextFloat(-5, 5) * 2));
                                }

                                if (ModeHandler.MasochistMode && !Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.wallBoss, NPCID.WallofFlesh))
                                {
                                    NPC.SpawnWOF(Main.player[npc.target].Center);
                                }
                            }
                        }
                    }
                }
            }*/
            return base.SafePreAI(npc);
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen >= 0)
                return;
            base.UpdateLifeRegen(npc, ref damage);

            if (npc.type == NPCID.VoodooDemon && npc.onFire)
            {
                damage /= 2;
                npc.lifeRegen /= 2;
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npc, npcLoot);
            FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.Blindfold, 50));
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.type == NPCID.Demon || npc.type == NPCID.VoodooDemon)
            {
                float radius = npc.width * 0.6f * FireballTrailScale;
                float maxOpacity = npc.Opacity * 0.7f * FireballTrailOpacity;
                Vector2[] anchorPoints = new Vector2[NPCID.Sets.TrailCacheLength[npc.type]];
                float[] opacities = new float[NPCID.Sets.TrailCacheLength[npc.type]];

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[npc.type]; i++)
                {
                    var oldOpacity = maxOpacity * (NPCID.Sets.TrailCacheLength[npc.type] - (float)i) / NPCID.Sets.TrailCacheLength[npc.type];
                    Vector2 oldCenter = npc.oldPos[i] + npc.Size * 0.5f;
                    anchorPoints[i] = oldCenter;
                    opacities[i] = oldOpacity;
                }

                Effect shader = ShaderEffect.Projectiles.HellFireballShader.Asset.Value;
                shader.Parameters["time"].SetValue(Main.GlobalTimeWrappedHourly);
                shader.Parameters["radius"].SetValue(radius);
                shader.Parameters["paletteLimit"].SetValue(7);
                shader.Parameters["paletteLerpStrength"].SetValue(2f);
                shader.Parameters["screenPosition"].SetValue(screenPos);
                shader.Parameters["screenSize"].SetValue(Main.ScreenSize.ToVector2());
                shader.Parameters["anchorPoints"].SetValue(anchorPoints);
                shader.Parameters["opacities"].SetValue(opacities);
                shader.Parameters["palette"].SetValue(FireTrailPalette_Default);

                Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.WavyNoise.Asset.Value;
                Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointWrap;

                Texture2D blackTile = TextureAssets.BlackTile.Value;
                Rectangle rekt = new((int)(Main.screenWidth * 0.5f), (int)(Main.screenHeight * 0.5f), Main.screenWidth, Main.screenHeight);

                spriteBatch.End(out var snapshot);
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, Main.Rasterizer, shader, Main.GameViewMatrix.TransformationMatrix);

                if (FireballTrailScale > 0.05f && FireballTrailOpacity > 0.05f)
                    spriteBatch.Draw(blackTile, rekt, null, default, 0f, blackTile.Size() * 0.5f, 0, 0f);

                spriteBatch.End();
                spriteBatch.Begin(snapshot);

                Texture2D baseTexture = TextureAssets.Npc[npc.type].Value;
                Vector2 drawPosition = npc.Center - screenPos + Vector2.UnitY * npc.gfxOffY;
                SpriteEffects effects = npc.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                Color demonColor = Color.Lerp(drawColor, new Color(30, 30, 30), MathHelper.Clamp(FireballTrailOpacity, 0f, 1f));
                spriteBatch.Draw(baseTexture, drawPosition, npc.frame, npc.GetAlpha(demonColor), npc.rotation, npc.frame.Size() * 0.5f, npc.scale, effects, 0f);

                if (EyeGlintIntensity > 0.06f)
                {
                    Color eyeGlintCoreColor = Color.Lerp(Color.Orange, Color.White, 0.8f);
                    //Vector2 glintOffset = new Vector2(12f * npc.spriteDirection, -11f).RotatedBy(npc.rotation);
                    Vector2 eyeGlintDrawPosition = drawPosition + new Vector2(12f * npc.spriteDirection, npc.type == NPCID.VoodooDemon ? -24f : -11f).RotatedBy(npc.rotation);
                    float eyeGlintPulse = MathHelper.Lerp(0.8f, 1.12f, MathF.Sin((float)((Main.timeForVisualEffects + npc.whoAmI) / 60f)) * 0.5f + 0.5f);

                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Deferred, CustomBlendStates.Subtractive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
                    for (int i = 0; i < 2; i++)
                        spriteBatch.Draw(EyeGlintStarTexture.Value, eyeGlintDrawPosition, null, npc.GetAlpha(Color.White), npc.rotation, EyeGlintStarTexture.Value.Size() * 0.5f, npc.scale * EyeGlintIntensity * eyeGlintPulse * 1.24f, 0, 0f);
                    spriteBatch.End();
                    spriteBatch.Begin(snapshot);

                    spriteBatch.Draw(EyeGlintStarTexture.Value, eyeGlintDrawPosition, null, (npc.GetAlpha(Color.Orange) * 0.84f) with { A = 0 }, npc.rotation, EyeGlintStarTexture.Size() * 0.5f, npc.scale * EyeGlintIntensity * eyeGlintPulse, 0, 0f);
                    spriteBatch.Draw(EyeGlintStarTexture.Value, eyeGlintDrawPosition, null, (npc.GetAlpha(eyeGlintCoreColor)) with { A = 0 }, npc.rotation, EyeGlintStarTexture.Size() * 0.5f, npc.scale * 0.48f * EyeGlintIntensity * eyeGlintPulse, 0, 0f);
                }

                return false;
            }

            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }

        private void UpdateFireballTrail(float scaleRate, float opacityRate, float? maxScale = null, float? maxOpacity = null)
        {
            FireballTrailScale = MathHelper.Lerp(FireballTrailScale, maxScale ?? 1f, scaleRate);
            FireballTrailOpacity = MathHelper.Lerp(FireballTrailOpacity, maxOpacity ?? 1f, opacityRate);
        }

        private void UpdateEyeGlint(float scaleRate, float? maxScale = null)
        {
            EyeGlintIntensity = MathHelper.Lerp(EyeGlintIntensity, maxScale ?? 1f, scaleRate);
        }
    }
}
